using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Learning;
using Kitsune.Domain.Enums;
using Kitsune.Domain.Modules.Dictionary;
using Kitsune.Domain.Modules.Learning;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Learning;

public sealed class SrsRepository(IDatabaseConnectionFactory connectionFactory) : ISrsRepository
{
    public async Task<SrsDueSummaryDto> GetGlobalDueSummaryAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new SrsDueSummaryDto(0, 0, 0, 0);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                COUNT(*) FILTER (WHERE "BoxLevel" > 0 AND "NextReviewDate" <= NOW())::int,
                COUNT(*) FILTER (WHERE "BoxLevel" > 0)::int,
                COUNT(*) FILTER (WHERE "BoxLevel" > 0 AND "VocabularyId" IS NOT NULL AND "NextReviewDate" <= NOW())::int,
                COUNT(*) FILTER (WHERE "BoxLevel" > 0 AND "KanjiId" IS NOT NULL AND "NextReviewDate" <= NOW())::int
            FROM public."SRSCards"
            WHERE "UserId" = @userId;
            """, connection);
        command.WithNullableInt("userId", userId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new SrsDueSummaryDto(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3))
            : new SrsDueSummaryDto(0, 0, 0, 0);
    }

    public async Task<SrsSessionDto> GetGlobalSrsSessionAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new SrsSessionDto("global", null, 0, 0, 0, []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var cards = await FetchCardsByConditionAsync(
            connection,
            userId,
            """c."BoxLevel" > 0""",
            null,
            null,
            cancellationToken);

        return BuildSessionSummary("global", null, cards);
    }

    public async Task<SrsSessionDto?> GetFolderSrsSessionAsync(
        int userId,
        int folderId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        if (!await ExistsRowByIdAsync(connection, """public."VocabularyFolder" """, folderId, cancellationToken))
        {
            return null;
        }

        var (vocabIds, kanjiIds) = await ResolveFolderDeckItemIdsAsync(connection, folderId, cancellationToken);
        await EnsureSrsCardsExistAsync(connection, userId, vocabIds, kanjiIds, initialBoxLevel: 0, cancellationToken);

        if (vocabIds.Length == 0 && kanjiIds.Length == 0)
        {
            return new SrsSessionDto("folder", folderId, 0, 0, 0, []);
        }

        var cards = await FetchCardsByConditionAsync(
            connection,
            userId,
            """(c."VocabularyId" = ANY(@vocabIds) OR c."KanjiId" = ANY(@kanjiIds))""",
            vocabIds,
            kanjiIds,
            cancellationToken);

        return BuildSessionSummary("folder", folderId, cards);
    }

    public async Task<SrsSessionDto?> GetLessonSrsSessionAsync(
        int userId,
        long lessonId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        if (!await ExistsRowByIdAsync(connection, """public."Lessons" """, lessonId, cancellationToken))
        {
            return null;
        }

        var unlockedItems = await FetchUnlockedLessonItemTargetsAsync(connection, userId, lessonId, cancellationToken);
        if (unlockedItems.Count == 0)
        {
            return new SrsSessionDto("lesson", lessonId, 0, 0, 0, []);
        }

        var vocabIds = unlockedItems.Where(i => i.VocabularyId.HasValue).Select(i => i.VocabularyId!.Value).Distinct().ToArray();
        var kanjiIds = unlockedItems.Where(i => i.KanjiId.HasValue).Select(i => i.KanjiId!.Value).Distinct().ToArray();

        await EnsureSrsCardsExistAsync(connection, userId, vocabIds, kanjiIds, initialBoxLevel: 1, cancellationToken);
        await LinkLessonItemsToSrsCardsAsync(connection, userId, unlockedItems, cancellationToken);

        var cards = await FetchCardsByConditionAsync(
            connection,
            userId,
            """(c."VocabularyId" = ANY(@vocabIds) OR c."KanjiId" = ANY(@kanjiIds))""",
            vocabIds,
            kanjiIds,
            cancellationToken);

        return BuildSessionSummary("lesson", lessonId, cards);
    }

    public async Task<SrsStatsOverviewDto> GetSrsStatsOverviewAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new SrsStatsOverviewDto(0, 0, 0, 0, [], [], []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var distribution = await FetchBoxDistributionAsync(connection, userId, cancellationToken);
        var (dueCards, accuracy) = await FetchDueAndAccuracyAsync(connection, userId, cancellationToken);
        var weakCards = await FetchTopWeakCardsAsync(connection, userId, cancellationToken);
        var trend = await FetchFourteenDayTrendAsync(connection, userId, cancellationToken);

        var totalCards = distribution.Sum(bucket => bucket.CardCount);
        var masteredCards = distribution.Where(bucket => bucket.BoxLevel >= 6).Sum(bucket => bucket.CardCount);

        return new SrsStatsOverviewDto(
            totalCards,
            dueCards,
            masteredCards,
            accuracy,
            distribution,
            weakCards,
            trend);
    }

    public Task<SrsReviewResultDto?> CompleteFlashcardReviewAsync(
        int userId,
        int cardId,
        CancellationToken cancellationToken = default) =>
        ApplySrsReviewTransitionAsync(
            userId,
            cardId,
            (box, ease, reps, utcNow) => SrsScheduler.CalculateFlashcardCompletion(box, ease, reps, utcNow),
            cancellationToken);

    public Task<SrsReviewResultDto?> SubmitSrsQuizReviewAsync(
        int userId,
        int cardId,
        bool isCorrect,
        CancellationToken cancellationToken = default) =>
        ApplySrsReviewTransitionAsync(
            userId,
            cardId,
            (box, ease, reps, utcNow) => SrsScheduler.CalculateQuizReviewTransition(box, ease, reps, isCorrect, utcNow),
            cancellationToken);

    private async Task<SrsReviewResultDto?> ApplySrsReviewTransitionAsync(
        int userId,
        int cardId,
        Func<int, decimal, int, DateTime, SrsScheduleTransition> calculateTransition,
        CancellationToken cancellationToken)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int currentBox;
        decimal currentEase;
        int currentRepetitions;
        await using (var selectCmd = new NpgsqlCommand("""
            SELECT "BoxLevel", "EaseFactor", "Repetitions"
            FROM public."SRSCards"
            WHERE "Id" = @cardId AND "UserId" = @userId
            FOR UPDATE;
            """, connection, transaction))
        {
            selectCmd.WithNullableInt("cardId", cardId).WithNullableInt("userId", userId);
            await using var reader = await selectCmd.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            currentBox = reader.GetInt32(0);
            currentEase = reader.GetDecimal(1);
            currentRepetitions = reader.GetInt32(2);
        }

        var transition = calculateTransition(currentBox, currentEase, currentRepetitions, DateTime.UtcNow);

        await using (var updateCmd = new NpgsqlCommand("""
            UPDATE public."SRSCards"
            SET "BoxLevel" = @nextBox,
                "EaseFactor" = @nextEase,
                "IntervalDays" = @intervalDays,
                "Repetitions" = @nextReps,
                "NextReviewDate" = @nextReview,
                "LastReviewedAt" = @reviewedAt
            WHERE "Id" = @cardId AND "UserId" = @userId;
            """, connection, transaction))
        {
            updateCmd
                .WithNullableInt("nextBox", transition.NextBoxLevel)
                .WithNumeric("nextEase", transition.NextEaseFactor)
                .WithNullableInt("intervalDays", transition.IntervalDays)
                .WithNullableInt("nextReps", transition.NextRepetitions)
                .WithTimestampUtc("nextReview", transition.NextReviewUtc)
                .WithTimestampUtc("reviewedAt", transition.ReviewedAtUtc)
                .WithNullableInt("cardId", cardId)
                .WithNullableInt("userId", userId);
            await updateCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var logCmd = new NpgsqlCommand("""
            INSERT INTO public."SRSReviewLogs"
                ("CardId", "Rating", "OldBoxLevel", "NewBoxLevel", "OldEaseFactor", "NewEaseFactor", "ReviewedAt")
            VALUES (@cardId, @rating, @oldBox, @newBox, @oldEase, @newEase, @reviewedAt);
            """, connection, transaction))
        {
            logCmd
                .WithNullableInt("cardId", cardId)
                .WithNullableInt("rating", (int)transition.Rating)
                .WithNullableInt("oldBox", transition.PreviousBoxLevel)
                .WithNullableInt("newBox", transition.NextBoxLevel)
                .WithNumeric("oldEase", transition.PreviousEaseFactor)
                .WithNumeric("newEase", transition.NextEaseFactor)
                .WithTimestampUtc("reviewedAt", transition.ReviewedAtUtc);
            await logCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return new SrsReviewResultDto(
            cardId,
            transition.PreviousBoxLevel,
            transition.NextBoxLevel,
            transition.IntervalDays,
            transition.NextRepetitions,
            transition.Rating,
            transition.NextReviewUtc,
            transition.ReviewedAtUtc);
    }

    internal static async Task EnsureSrsCardsExistAsync(
        NpgsqlConnection connection,
        int userId,
        int[] vocabularyIds,
        int[] kanjiIds,
        int initialBoxLevel,
        CancellationToken cancellationToken)
    {
        var nowUtc = DateTime.UtcNow;
        if (vocabularyIds.Length > 0)
        {
            await using var vocabCmd = new NpgsqlCommand("""
                INSERT INTO public."SRSCards"
                    ("UserId", "VocabularyId", "BoxLevel", "EaseFactor", "IntervalDays", "Repetitions", "NextReviewDate")
                SELECT @userId, vid, @boxLevel, @easeFactor, 0, 0, @nextReview
                FROM UNNEST(@vocabIds) AS vid
                ON CONFLICT ("UserId", "VocabularyId") DO UPDATE
                    SET "BoxLevel" = GREATEST(public."SRSCards"."BoxLevel", EXCLUDED."BoxLevel");
                """, connection);
            vocabCmd
                .WithNullableInt("userId", userId)
                .WithIntArray("vocabIds", vocabularyIds)
                .WithNullableInt("boxLevel", initialBoxLevel)
                .WithNumeric("easeFactor", SrsScheduler.DefaultEaseFactor)
                .WithTimestampUtc("nextReview", nowUtc);
            await vocabCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        if (kanjiIds.Length > 0)
        {
            await using var kanjiCmd = new NpgsqlCommand("""
                INSERT INTO public."SRSCards"
                    ("UserId", "KanjiId", "BoxLevel", "EaseFactor", "IntervalDays", "Repetitions", "NextReviewDate")
                SELECT @userId, kid, @boxLevel, @easeFactor, 0, 0, @nextReview
                FROM UNNEST(@kanjiIds) AS kid
                ON CONFLICT ("UserId", "KanjiId") DO UPDATE
                    SET "BoxLevel" = GREATEST(public."SRSCards"."BoxLevel", EXCLUDED."BoxLevel");
                """, connection);
            kanjiCmd
                .WithNullableInt("userId", userId)
                .WithIntArray("kanjiIds", kanjiIds)
                .WithNullableInt("boxLevel", initialBoxLevel)
                .WithNumeric("easeFactor", SrsScheduler.DefaultEaseFactor)
                .WithTimestampUtc("nextReview", nowUtc);
            await kanjiCmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    internal static async Task LinkLessonItemsToSrsCardsAsync(
        NpgsqlConnection connection,
        int userId,
        IReadOnlyList<(long LessonItemId, int? VocabularyId, int? KanjiId)> items,
        CancellationToken cancellationToken)
    {
        foreach (var item in items)
        {
            await using var linkCmd = new NpgsqlCommand("""
                INSERT INTO public."SrsCardLessons" ("UserId", "CardId", "LessonItemId")
                SELECT @userId, c."Id", @lessonItemId
                FROM public."SRSCards" c
                WHERE c."UserId" = @userId
                  AND ((@vocabId IS NOT NULL AND c."VocabularyId" = @vocabId)
                       OR (@kanjiId IS NOT NULL AND c."KanjiId" = @kanjiId))
                LIMIT 1
                ON CONFLICT ("UserId", "LessonItemId") DO NOTHING;
                """, connection);
            linkCmd
                .WithNullableInt("userId", userId)
                .WithNullableBigInt("lessonItemId", item.LessonItemId)
                .WithNullableInt("vocabId", item.VocabularyId)
                .WithNullableInt("kanjiId", item.KanjiId);
            await linkCmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<(int[] VocabIds, int[] KanjiIds)> ResolveFolderDeckItemIdsAsync(
        NpgsqlConnection connection,
        int folderId,
        CancellationToken cancellationToken)
    {
        var vocabIds = new List<int>();
        var allRowIds = new List<int>();

        await using (var cmd = new NpgsqlCommand("""
            SELECT "Id", "SpecificData"::text
            FROM public."Vocabularies"
            WHERE "FolderId" = @folderId;
            """, connection))
        {
            cmd.WithNullableInt("folderId", folderId);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var id = reader.GetInt32(0);
                var specificData = reader.GetNullableString(1);
                allRowIds.Add(id);
                if (!JapaneseTextParser.IsKanjiOnlyFolderItem(specificData))
                {
                    vocabIds.Add(id);
                }
            }
        }

        if (allRowIds.Count == 0)
        {
            return ([], []);
        }

        var kanjiIds = new List<int>();
        await using (var kanjiCmd = new NpgsqlCommand("""
            SELECT DISTINCT "KanjiId"
            FROM public."KanjiComponents"
            WHERE "VocabularyId" = ANY(@rowIds);
            """, connection))
        {
            kanjiCmd.WithIntArray("rowIds", [.. allRowIds]);
            await using var reader = await kanjiCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                kanjiIds.Add(reader.GetInt32(0));
            }
        }

        return ([.. vocabIds], [.. kanjiIds]);
    }

    private static async Task<IReadOnlyList<(long LessonItemId, int? VocabularyId, int? KanjiId)>>
        FetchUnlockedLessonItemTargetsAsync(
            NpgsqlConnection connection,
            int userId,
            long lessonId,
            CancellationToken cancellationToken)
    {
        int completedCount = 0;
        await using (var progressCmd = new NpgsqlCommand("""
            SELECT COALESCE("CompletedItemCount", 0)
            FROM public."UserLessonProgress"
            WHERE "UserId" = @userId AND "LessonId" = @lessonId;
            """, connection))
        {
            progressCmd.WithNullableBigInt("userId", userId).WithNullableBigInt("lessonId", lessonId);
            var scalar = await progressCmd.ExecuteScalarAsync(cancellationToken);
            if (scalar is not null and not DBNull)
            {
                completedCount = Convert.ToInt32(scalar);
            }
        }

        var limitClause = completedCount > 0 ? "LIMIT @unlockedLimit" : string.Empty;
        await using var itemsCmd = new NpgsqlCommand($"""
            SELECT "Id", "VocabularyId", "KanjiId"
            FROM public."LessonItems"
            WHERE "LessonId" = @lessonId
            ORDER BY "OrderIndex" ASC, "Id" ASC
            {limitClause};
            """, connection);
        itemsCmd.WithNullableBigInt("lessonId", lessonId);
        if (completedCount > 0)
        {
            itemsCmd.WithNullableInt("unlockedLimit", completedCount);
        }

        var targets = new List<(long, int?, int?)>();
        await using var reader = await itemsCmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            targets.Add((
                reader.GetInt64(0),
                reader.IsDBNull(1) ? null : Convert.ToInt32(reader.GetInt64(1)),
                reader.IsDBNull(2) ? null : Convert.ToInt32(reader.GetInt64(2))));
        }

        return targets;
    }

    private static async Task<IReadOnlyList<SrsCardItemDto>> FetchCardsByConditionAsync(
        NpgsqlConnection connection,
        int userId,
        string conditionSql,
        int[]? vocabIds,
        int[]? kanjiIds,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand($"""
            SELECT
                c."Id", c."VocabularyId", c."KanjiId", c."BoxLevel", c."EaseFactor",
                c."IntervalDays", c."Repetitions", c."NextReviewDate", c."LastReviewedAt",
                (c."BoxLevel" > 0 AND c."NextReviewDate" <= NOW()) AS is_due,
                (SELECT COUNT(*)::int FROM public."SRSReviewLogs" rl WHERE rl."CardId" = c."Id" AND rl."Rating" = 1),
                COALESCE(v."Word", k."Character", '') AS primary_text,
                COALESCE(v."Pronunciation", k."Onyomi", k."Kunyomi") AS reading_text,
                COALESCE(v."Meaning", k."Meaning", '') AS meaning_text,
                COALESCE(k."AmHanViet", k."Mnemonic") AS extra_hint
            FROM public."SRSCards" c
            LEFT JOIN public."Vocabularies" v ON v."Id" = c."VocabularyId"
            LEFT JOIN public."Kanji" k ON k."Id" = c."KanjiId"
            WHERE c."UserId" = @userId AND ({conditionSql})
            ORDER BY is_due DESC, c."BoxLevel" ASC, c."NextReviewDate" ASC;
            """, connection);
        cmd.WithNullableInt("userId", userId);
        if (vocabIds is not null)
        {
            cmd.WithIntArray("vocabIds", vocabIds);
        }

        if (kanjiIds is not null)
        {
            cmd.WithIntArray("kanjiIds", kanjiIds);
        }

        var cards = new List<SrsCardItemDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var vocabId = reader.GetNullableInt32(1);
            var kanjiId = reader.GetNullableInt32(2);
            cards.Add(new SrsCardItemDto(
                reader.GetInt32(0),
                vocabId.HasValue ? SrsTargetType.Vocabulary : SrsTargetType.Kanji,
                vocabId,
                kanjiId,
                reader.GetInt32(3),
                reader.GetDecimal(4),
                reader.GetInt32(5),
                reader.GetInt32(6),
                reader.GetDateTime(7),
                reader.GetNullableDateTime(8),
                reader.GetBoolean(9),
                reader.GetInt32(10),
                reader.GetString(11),
                reader.GetNullableString(12),
                reader.GetString(13),
                reader.GetNullableString(14)));
        }

        return cards;
    }

    private static async Task<IReadOnlyList<SrsBoxBucketDto>> FetchBoxDistributionAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT "BoxLevel", COUNT(*)::int
            FROM public."SRSCards"
            WHERE "UserId" = @userId
            GROUP BY "BoxLevel"
            ORDER BY "BoxLevel" ASC;
            """, connection);
        cmd.WithNullableInt("userId", userId);

        var counts = new Dictionary<int, int>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            counts[reader.GetInt32(0)] = reader.GetInt32(1);
        }

        return Enumerable.Range(0, 8)
            .Select(level => new SrsBoxBucketDto(level, counts.GetValueOrDefault(level, 0)))
            .ToList();
    }

    private static async Task<(int DueCards, double Accuracy)> FetchDueAndAccuracyAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT
                (SELECT COUNT(*)::int FROM public."SRSCards" WHERE "UserId" = @userId AND "BoxLevel" > 0 AND "NextReviewDate" <= NOW()),
                (SELECT COALESCE(ROUND(COUNT(*) FILTER (WHERE rl."Rating" >= 3)::numeric * 100 / NULLIF(COUNT(*), 0), 1), 0)::double precision
                 FROM public."SRSReviewLogs" rl
                 INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId"
                 WHERE c."UserId" = @userId);
            """, connection);
        cmd.WithNullableInt("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? (reader.GetInt32(0), reader.GetDouble(1))
            : (0, 0d);
    }

    private static async Task<IReadOnlyList<SrsWeakCardDto>> FetchTopWeakCardsAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT
                c."Id", c."VocabularyId",
                COALESCE(v."Word", k."Character", '') AS label,
                COALESCE(v."Meaning", k."Meaning", '') AS meaning,
                COUNT(rl."Id")::int AS wrong_count,
                c."BoxLevel"
            FROM public."SRSReviewLogs" rl
            INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId"
            LEFT JOIN public."Vocabularies" v ON v."Id" = c."VocabularyId"
            LEFT JOIN public."Kanji" k ON k."Id" = c."KanjiId"
            WHERE c."UserId" = @userId AND rl."Rating" = 1
            GROUP BY c."Id", c."VocabularyId", v."Word", k."Character", v."Meaning", k."Meaning", c."BoxLevel"
            ORDER BY wrong_count DESC, c."BoxLevel" ASC
            LIMIT 5;
            """, connection);
        cmd.WithNullableInt("userId", userId);

        var items = new List<SrsWeakCardDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new SrsWeakCardDto(
                reader.GetInt32(0),
                reader.IsDBNull(1) ? SrsTargetType.Kanji : SrsTargetType.Vocabulary,
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetInt32(5)));
        }

        return items;
    }

    private static async Task<IReadOnlyList<SrsDailyTrendDto>> FetchFourteenDayTrendAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            WITH days AS (
                SELECT generate_series(CURRENT_DATE - INTERVAL '13 days', CURRENT_DATE, INTERVAL '1 day')::date AS day_date
            )
            SELECT
                TO_CHAR(d.day_date, 'YYYY-MM-DD'),
                COUNT(rl."Id")::int,
                COUNT(rl."Id") FILTER (WHERE rl."Rating" >= 3)::int
            FROM days d
            LEFT JOIN public."SRSReviewLogs" rl ON rl."ReviewedAt"::date = d.day_date
                AND EXISTS (SELECT 1 FROM public."SRSCards" c WHERE c."Id" = rl."CardId" AND c."UserId" = @userId)
            GROUP BY d.day_date
            ORDER BY d.day_date ASC;
            """, connection);
        cmd.WithNullableInt("userId", userId);

        var trend = new List<SrsDailyTrendDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            trend.Add(new SrsDailyTrendDto(reader.GetString(0), reader.GetInt32(1), reader.GetInt32(2)));
        }

        return trend;
    }

    private static async Task<bool> ExistsRowByIdAsync(
        NpgsqlConnection connection,
        string qualifiedTable,
        long id,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand($"SELECT EXISTS(SELECT 1 FROM {qualifiedTable} WHERE \"Id\" = @id);", connection);
        cmd.WithNullableBigInt("id", id);
        return Convert.ToBoolean(await cmd.ExecuteScalarAsync(cancellationToken));
    }

    private static SrsSessionDto BuildSessionSummary(string scopeKind, long? scopeId, IReadOnlyList<SrsCardItemDto> cards) =>
        new(
            scopeKind,
            scopeId,
            cards.Count,
            cards.Count(card => card.IsDue),
            cards.Count(card => card.BoxLevel == 0),
            cards);
}

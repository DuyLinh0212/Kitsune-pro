using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Learning;
using Kitsune.Domain.Enums;
using Kitsune.Domain.Modules.Learning;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Learning;

public sealed class LearningReadRepository(IDatabaseConnectionFactory connectionFactory)
    : ILearningReadRepository
{
    public async Task<PagedResult<LearningTopicSummaryDto>> SearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<LearningTopicSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? jlptFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;
        bool? publishedFilter = query.PublishFilter switch
        {
            TopicPublishFilter.Published => true,
            TopicPublishFilter.Draft => false,
            _ => null
        };

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Topics" t
            WHERE (@keyword IS NULL OR t."Title" ILIKE @keyword OR COALESCE(t."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR t."JlptLevel" = @jlptLevel)
              AND (@isPublished IS NULL OR t."IsPublished" = @isPublished);
            """, connection))
        {
            countCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableBool("isPublished", publishedFilter);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<LearningTopicSummaryDto>([], 0, page, pageSize);
        }

        var items = new List<LearningTopicSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand("""
            SELECT
                t."Id", t."Title", t."Description", t."JlptLevel", t."IsPublished",
                (SELECT COUNT(*)::int FROM public."Lessons" l WHERE l."TopicId" = t."Id" AND (@isPublished IS NULL OR l."IsPublished" = @isPublished)),
                t."CreatedAt", t."ImageUrl",
                CASE WHEN @userId IS NULL THEN 0 ELSE (
                    SELECT COUNT(*)::int
                    FROM public."Lessons" l
                    INNER JOIN public."UserLessonProgress" p ON p."LessonId" = l."Id" AND p."UserId" = @userId
                    WHERE l."TopicId" = t."Id" AND p."CompletedAt" IS NOT NULL
                ) END
            FROM public."Topics" t
            WHERE (@keyword IS NULL OR t."Title" ILIKE @keyword OR COALESCE(t."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR t."JlptLevel" = @jlptLevel)
              AND (@isPublished IS NULL OR t."IsPublished" = @isPublished)
            ORDER BY t."JlptLevel" DESC NULLS LAST, t."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableBool("isPublished", publishedFilter)
                .WithNullableInt("userId", query.CurrentUserId)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var lessonCount = reader.GetInt32(5);
                var completedLessons = reader.GetInt32(8);
                var progressPct = lessonCount > 0
                    ? Math.Round(completedLessons * 100d / lessonCount, 1)
                    : 0d;

                items.Add(new LearningTopicSummaryDto(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetNullableString(2),
                    reader.GetNullableInt32(3),
                    reader.GetBoolean(4),
                    lessonCount,
                    reader.GetFieldValue<DateTimeOffset>(6),
                    reader.GetNullableString(7),
                    completedLessons,
                    progressPct));
            }
        }

        return new PagedResult<LearningTopicSummaryDto>(items, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyList<LearningLessonSummaryDto>> GetLessonsByTopicIdAsync(
        long topicId,
        int? currentUserId,
        bool includeDrafts,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                l."Id", l."TopicId", l."Title", l."Description", l."OrderIndex",
                l."EstimatedMinutes", l."IsPublished",
                (SELECT COUNT(*)::int FROM public."LessonItems" li WHERE li."LessonId" = l."Id"),
                COALESCE(p."CompletedItemCount", 0),
                (p."CompletedAt" IS NOT NULL),
                l."CreatedAt"
            FROM public."Lessons" l
            LEFT JOIN public."UserLessonProgress" p ON p."LessonId" = l."Id" AND p."UserId" = @userId
            WHERE l."TopicId" = @topicId
              AND (@includeDrafts = TRUE OR l."IsPublished" = TRUE)
            ORDER BY l."OrderIndex" ASC, l."Id" ASC;
            """, connection);
        command
            .WithNullableBigInt("topicId", topicId)
            .WithNullableInt("userId", currentUserId)
            .WithNullableBool("includeDrafts", includeDrafts);

        var items = new List<LearningLessonSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new LearningLessonSummaryDto(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetInt32(4),
                reader.GetInt32(5),
                reader.GetBoolean(6),
                reader.GetInt32(7),
                reader.GetInt32(8),
                reader.GetBoolean(9),
                reader.GetFieldValue<DateTimeOffset>(10)));
        }

        return items;
    }

    public async Task<LearningLessonDetailDto?> GetLessonDetailByIdAsync(
        long lessonId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        LearningLessonDetailDto? header = null;

        await using (var headerCmd = new NpgsqlCommand("""
            SELECT
                l."Id", l."TopicId", l."Title", l."Description", l."OrderIndex",
                l."EstimatedMinutes", l."IsPublished",
                COALESCE(p."CompletedItemCount", 0), p."LastItemId", p."CompletedAt"
            FROM public."Lessons" l
            LEFT JOIN public."UserLessonProgress" p ON p."LessonId" = l."Id" AND p."UserId" = @userId
            WHERE l."Id" = @lessonId;
            """, connection))
        {
            headerCmd.WithNullableBigInt("lessonId", lessonId).WithNullableInt("userId", currentUserId);
            await using var reader = await headerCmd.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                header = new LearningLessonDetailDto(
                    reader.GetInt64(0),
                    reader.GetInt64(1),
                    reader.GetString(2),
                    reader.GetNullableString(3),
                    reader.GetInt32(4),
                    reader.GetInt32(5),
                    reader.GetBoolean(6),
                    reader.GetInt32(7),
                    reader.GetNullableInt64(8),
                    reader.GetNullableDateTimeOffset(9),
                    []);
            }
        }

        if (header is null)
        {
            return null;
        }

        var items = await FetchLessonItemsAsync(connection, lessonId, cancellationToken);
        return header with { Items = items };
    }

    public async Task<IReadOnlyList<MinigameVocabularyItemDto>> GetRandomMinigameVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            WITH bounds AS (
                SELECT COALESCE(MIN("Id"), 1) AS min_id, COALESCE(MAX("Id"), 1) AS max_id FROM public."Vocabularies"
            ),
            pivot AS (
                SELECT floor(random() * (max_id - min_id + 1) + min_id)::int AS start_id FROM bounds
            )
            SELECT v."Id", v."Word", v."Pronunciation", v."Meaning"
            FROM public."Vocabularies" v
            CROSS JOIN pivot p
            WHERE v."Id" >= p.start_id
              AND v."Pronunciation" IS NOT NULL
              AND BTRIM(v."Pronunciation") <> ''
              AND BTRIM(v."Meaning") <> ''
            ORDER BY v."Id" ASC
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("limit", limit);

        var items = new List<MinigameVocabularyItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new MinigameVocabularyItemDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)));
        }

        return items;
    }

    public async Task<IReadOnlyList<KnowledgeSkillDto>> GetAllKnowledgeSkillsAsync(
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT "Code", "Label", "Category"
            FROM public."KnowledgeSkills"
            ORDER BY "Category" ASC, "Code" ASC;
            """, connection);

        var skills = new List<KnowledgeSkillDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            skills.Add(new KnowledgeSkillDto(
                reader.GetString(0),
                reader.GetString(1),
                EnumDatabaseMapper.ParseKnowledgeSkillCategory(reader.GetString(2))));
        }

        return skills;
    }

    public async Task<KnowledgeGraphProfileDto> GetUserKnowledgeGraphProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new KnowledgeGraphProfileDto(0, 0, []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT "SkillCode", "Label", "Category", "Attempts", "Correct", "Score", "LastEvidenceAt"
            FROM public."LearningKnowledgeStats"
            WHERE "UserId" = @userId
            ORDER BY "Score" ASC, "Attempts" DESC;
            """, connection);
        command.WithNullableBigInt("userId", userId);

        var nodes = new List<KnowledgeGraphNodeDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var attempts = reader.GetInt32(3);
            var correct = reader.GetInt32(4);
            var score = reader.GetInt32(5);
            nodes.Add(new KnowledgeGraphNodeDto(
                reader.GetString(0),
                reader.GetString(1),
                EnumDatabaseMapper.ParseKnowledgeSkillCategory(reader.GetString(2)),
                attempts,
                correct,
                score,
                KnowledgeSkillClassifier.ClassifyNodeMastery(attempts, score),
                reader.GetNullableDateTimeOffset(6)));
        }

        return SummarizeKnowledgeGraphNodes(nodes);
    }

    public async Task<KnowledgeGraphProfileDto> GetExamAttemptKnowledgeGraphAsync(
        int userId,
        long attemptId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new KnowledgeGraphProfileDto(0, 0, []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                s."Code", s."Label", s."Category",
                COUNT(*)::int AS attempts,
                (COUNT(*) FILTER (WHERE e."IsCorrect"))::int AS correct,
                ROUND((COUNT(*) FILTER (WHERE e."IsCorrect"))::numeric * 100 / NULLIF(COUNT(*), 0))::int AS score,
                MAX(e."OccurredAt")
            FROM public."LearningEvidence" e
            INNER JOIN public."KnowledgeSkills" s ON s."Code" = e."SkillCode"
            WHERE e."UserId" = @userId AND e."SourceAttemptId" = @attemptId
            GROUP BY s."Code", s."Label", s."Category"
            ORDER BY score ASC, attempts DESC;
            """, connection);
        command.WithNullableBigInt("userId", userId).WithNullableBigInt("attemptId", attemptId);

        var nodes = new List<KnowledgeGraphNodeDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var attempts = reader.GetInt32(3);
            var correct = reader.GetInt32(4);
            var score = reader.GetInt32(5);
            nodes.Add(new KnowledgeGraphNodeDto(
                reader.GetString(0),
                reader.GetString(1),
                EnumDatabaseMapper.ParseKnowledgeSkillCategory(reader.GetString(2)),
                attempts,
                correct,
                score,
                KnowledgeSkillClassifier.ClassifyNodeMastery(attempts, score),
                reader.GetNullableDateTimeOffset(6)));
        }

        return SummarizeKnowledgeGraphNodes(nodes);
    }

    public async Task<UserLearningStatsDto> GetCurrentUserLearningStatsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new UserLearningStatsDto(0, 0, 0, 0, 0, 0, []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        var (dueCount, todayReviewed, totalQuizzes, totalExams, totalReviews) =
            await FetchHeadlineUserLearningCountsAsync(connection, userId, cancellationToken);
        var streakDays = await CalculateUserStreakDaysAsync(connection, userId, cancellationToken);
        var weeklyActivity = await FetchWeeklyLearningActivityAsync(connection, userId, cancellationToken);
        var totalXp = (totalReviews * 10) + (totalQuizzes * 25) + (totalExams * 50);

        return new UserLearningStatsDto(
            streakDays,
            totalXp,
            dueCount,
            todayReviewed,
            totalQuizzes,
            totalExams,
            weeklyActivity);
    }

    public async Task<IReadOnlyList<LeaderboardEntryDto>> GetQuizLeaderboardAsync(
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                u."Id",
                COALESCE(NULLIF(u."FullName", ''), u."Username", 'Learner') AS display_name,
                u."AvatarUrl",
                COUNT(qa."Id")::int AS quiz_count,
                ROUND(AVG(qa."AccuracyPercentage")::numeric, 2)::double precision AS avg_accuracy,
                COALESCE(SUM(qa."CorrectAnswersCount"), 0)::int AS total_correct
            FROM public."QuizAttempts" qa
            INNER JOIN public."Users" u ON u."Id" = qa."UserId"
            WHERE u."IsActive" = TRUE
            GROUP BY u."Id", u."FullName", u."Username", u."AvatarUrl"
            ORDER BY avg_accuracy DESC, quiz_count DESC, total_correct DESC
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("limit", limit);

        var entries = new List<LeaderboardEntryDto>();
        var rank = 1;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            entries.Add(new LeaderboardEntryDto(
                rank++,
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetNullableString(2),
                reader.GetInt32(3),
                reader.GetDouble(4),
                reader.GetInt32(5)));
        }

        return entries;
    }

    private static async Task<IReadOnlyList<LessonItemDetailDto>> FetchLessonItemsAsync(
        NpgsqlConnection connection,
        long lessonId,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT
                li."Id", li."LessonId", li."VocabularyId", li."KanjiId", li."SourceFolderId", li."OrderIndex",
                COALESCE(v."Word", k."Character", '') AS primary_text,
                COALESCE(v."Pronunciation", k."Onyomi", k."Kunyomi") AS reading_text,
                COALESCE(v."Meaning", k."Meaning", '') AS meaning_text,
                k."AmHanViet" AS secondary_meta,
                li."ExampleSentence", li."ExampleTranslation"
            FROM public."LessonItems" li
            LEFT JOIN public."Vocabularies" v ON v."Id" = li."VocabularyId"
            LEFT JOIN public."Kanji" k ON k."Id" = li."KanjiId"
            WHERE li."LessonId" = @lessonId
            ORDER BY li."OrderIndex" ASC, li."Id" ASC;
            """, connection);
        command.WithNullableBigInt("lessonId", lessonId);

        var items = new List<LessonItemDetailDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var vocabId = reader.GetNullableInt64(2);
            var kanjiId = reader.GetNullableInt64(3);
            items.Add(new LessonItemDetailDto(
                reader.GetInt64(0),
                reader.GetInt64(1),
                vocabId.HasValue ? SrsTargetType.Vocabulary : SrsTargetType.Kanji,
                vocabId,
                kanjiId,
                reader.GetNullableInt64(4),
                reader.GetInt32(5),
                reader.GetString(6),
                reader.GetNullableString(7),
                reader.GetString(8),
                reader.GetNullableString(9),
                reader.GetNullableString(10),
                reader.GetNullableString(11)));
        }

        return items;
    }

    private static async Task<(int Due, int TodayReviewed, int Quizzes, int Exams, int TotalReviews)>
        FetchHeadlineUserLearningCountsAsync(
            NpgsqlConnection connection,
            int userId,
            CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT
                (SELECT COUNT(*)::int FROM public."SRSCards" WHERE "UserId" = @userId AND "BoxLevel" > 0 AND "NextReviewDate" <= NOW()),
                (SELECT COUNT(*)::int FROM public."SRSReviewLogs" rl INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId" WHERE c."UserId" = @userId AND rl."ReviewedAt" >= CURRENT_DATE),
                (SELECT COUNT(*)::int FROM public."QuizAttempts" WHERE "UserId" = @userId),
                (SELECT COUNT(*)::int FROM public."ExamAttempts" WHERE "UserId" = @userId),
                (SELECT COUNT(*)::int FROM public."SRSReviewLogs" rl INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId" WHERE c."UserId" = @userId);
            """, connection);
        cmd.WithNullableInt("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4))
            : (0, 0, 0, 0, 0);
    }

    private static async Task<int> CalculateUserStreakDaysAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT DISTINCT activity_day
            FROM (
                SELECT rl."ReviewedAt"::date AS activity_day
                FROM public."SRSReviewLogs" rl
                INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId"
                WHERE c."UserId" = @userId
                UNION
                SELECT qa."CreatedAt"::date AS activity_day FROM public."QuizAttempts" qa WHERE qa."UserId" = @userId
                UNION
                SELECT ea."CreatedAt"::date AS activity_day FROM public."ExamAttempts" ea WHERE ea."UserId" = @userId
            ) days
            ORDER BY activity_day DESC
            LIMIT 365;
            """, connection);
        cmd.WithNullableInt("userId", userId);

        var dates = new List<DateOnly>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            dates.Add(reader.GetFieldValue<DateOnly>(0));
        }

        if (dates.Count == 0)
        {
            return 0;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dates[0] < today.AddDays(-1))
        {
            return 0;
        }

        var streak = 1;
        for (var i = 1; i < dates.Count; i++)
        {
            if (dates[i] == dates[i - 1].AddDays(-1))
            {
                streak++;
            }
            else
            {
                break;
            }
        }

        return streak;
    }

    private static async Task<IReadOnlyList<DailyLearningActivityDto>> FetchWeeklyLearningActivityAsync(
        NpgsqlConnection connection,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            WITH days AS (
                SELECT generate_series(CURRENT_DATE - INTERVAL '6 days', CURRENT_DATE, INTERVAL '1 day')::date AS day_date
            )
            SELECT
                TO_CHAR(d.day_date, 'YYYY-MM-DD'),
                (SELECT COUNT(*)::int FROM public."SRSReviewLogs" rl INNER JOIN public."SRSCards" c ON c."Id" = rl."CardId" WHERE c."UserId" = @userId AND rl."ReviewedAt"::date = d.day_date),
                (SELECT COUNT(*)::int FROM public."QuizAttempts" qa WHERE qa."UserId" = @userId AND qa."CreatedAt"::date = d.day_date),
                (SELECT COUNT(*)::int FROM public."ExamAttempts" ea WHERE ea."UserId" = @userId AND ea."CreatedAt"::date = d.day_date)
            FROM days d
            ORDER BY d.day_date ASC;
            """, connection);
        cmd.WithNullableInt("userId", userId);

        var list = new List<DailyLearningActivityDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new DailyLearningActivityDto(
                reader.GetString(0),
                reader.GetInt32(1),
                reader.GetInt32(2),
                reader.GetInt32(3)));
        }

        return list;
    }

    private static KnowledgeGraphProfileDto SummarizeKnowledgeGraphNodes(IReadOnlyList<KnowledgeGraphNodeDto> nodes)
    {
        var totalAttempts = nodes.Sum(node => node.Attempts);
        var totalCorrect = nodes.Sum(node => node.Correct);
        var accuracy = totalAttempts > 0 ? Math.Round(totalCorrect * 100d / totalAttempts, 1) : 0d;
        return new KnowledgeGraphProfileDto(totalAttempts, accuracy, nodes);
    }
}

using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Learning;
using Kitsune.Domain.Common;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Learning;

public sealed class LearningWriteRepository(
    IDatabaseConnectionFactory connectionFactory,
    ILearningReadRepository readRepository) : ILearningWriteRepository
{
    public async Task<UserLessonProgressDto?> UpsertUserLessonProgressAsync(
        int userId,
        long lessonId,
        UpsertUserLessonProgressCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalItems;
        await using (var checkCmd = new NpgsqlCommand("""
            SELECT EXISTS(SELECT 1 FROM public."Lessons" WHERE "Id" = @lessonId),
                   (SELECT COUNT(*)::int FROM public."LessonItems" WHERE "LessonId" = @lessonId);
            """, connection))
        {
            checkCmd.WithNullableBigInt("lessonId", lessonId);
            await using var reader = await checkCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            if (!reader.GetBoolean(0))
            {
                return null;
            }

            totalItems = reader.GetInt32(1);
        }

        var clampedCompleted = totalItems > 0
            ? Math.Clamp(command.CompletedItemCount, 0, totalItems)
            : command.CompletedItemCount;
        var isCompleted = totalItems > 0 && clampedCompleted >= totalItems;
        var nowOffset = DateTimeOffset.UtcNow;

        DateTimeOffset lastStudiedAt;
        DateTimeOffset? completedAt;
        await using (var upsertCmd = new NpgsqlCommand("""
            INSERT INTO public."UserLessonProgress"
                ("UserId", "LessonId", "CompletedItemCount", "LastItemId", "StartedAt", "LastStudiedAt", "CompletedAt")
            VALUES (@userId, @lessonId, @completedCount, @lastItemId, @nowOffset, @nowOffset, @completedAt)
            ON CONFLICT ("UserId", "LessonId") DO UPDATE
            SET "CompletedItemCount" = GREATEST(public."UserLessonProgress"."CompletedItemCount", EXCLUDED."CompletedItemCount"),
                "LastItemId" = COALESCE(EXCLUDED."LastItemId", public."UserLessonProgress"."LastItemId"),
                "LastStudiedAt" = EXCLUDED."LastStudiedAt",
                "CompletedAt" = COALESCE(public."UserLessonProgress"."CompletedAt", EXCLUDED."CompletedAt")
            RETURNING "CompletedItemCount", "LastItemId", "LastStudiedAt", "CompletedAt";
            """, connection))
        {
            upsertCmd
                .WithNullableBigInt("userId", userId)
                .WithNullableBigInt("lessonId", lessonId)
                .WithNullableInt("completedCount", clampedCompleted)
                .WithNullableBigInt("lastItemId", command.LastItemId)
                .WithTimestamptzUtc("nowOffset", nowOffset)
                .WithTimestamptzUtc("completedAt", isCompleted ? nowOffset : null);

            await using var reader = await upsertCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            clampedCompleted = reader.GetInt32(0);
            lastStudiedAt = reader.GetFieldValue<DateTimeOffset>(2);
            completedAt = reader.GetNullableDateTimeOffset(3);
        }

        if (clampedCompleted > 0)
        {
            await SyncUnlockedLessonItemsToSrsAsync(connection, userId, lessonId, clampedCompleted, cancellationToken);
        }

        return new UserLessonProgressDto(lessonId, clampedCompleted, totalItems, command.LastItemId, lastStudiedAt, completedAt);
    }

    public async Task<LearningTopicSummaryDto> CreateTopicAsync(
        int creatorUserId,
        CreateLearningTopicCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."Topics" ("Title", "Description", "ImageUrl", "JlptLevel", "IsPublished", "CreatedBy")
            VALUES (@title, @description, @imageUrl, @jlptLevel, @isPublished, @createdBy)
            RETURNING "Id", "Title", "Description", "JlptLevel", "IsPublished", "CreatedAt", "ImageUrl";
            """, connection);
        cmd
            .WithNullableText("title", command.Title.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableText("imageUrl", command.ImageUrl?.Trim())
            .WithNullableInt("jlptLevel", command.JlptLevel)
            .WithNullableBool("isPublished", command.IsPublished)
            .WithNullableBigInt("createdBy", creatorUserId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return new LearningTopicSummaryDto(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetNullableString(2),
            reader.GetNullableInt32(3),
            reader.GetBoolean(4),
            0,
            reader.GetFieldValue<DateTimeOffset>(5),
            reader.GetNullableString(6));
    }

    public async Task<LearningTopicSummaryDto?> UpdateTopicAsync(
        long topicId,
        UpdateLearningTopicCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Topics"
            SET "Title" = COALESCE(@title, "Title"),
                "Description" = COALESCE(@description, "Description"),
                "ImageUrl" = COALESCE(@imageUrl, "ImageUrl"),
                "JlptLevel" = COALESCE(@jlptLevel, "JlptLevel"),
                "UpdatedAt" = NOW()
            WHERE "Id" = @topicId
            RETURNING "Id", "Title", "Description", "JlptLevel", "IsPublished",
                      (SELECT COUNT(*)::int FROM public."Lessons" l WHERE l."TopicId" = public."Topics"."Id"),
                      "CreatedAt", "ImageUrl";
            """, connection);
        cmd
            .WithNullableBigInt("topicId", topicId)
            .WithNullableText("title", command.Title?.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableText("imageUrl", command.ImageUrl?.Trim())
            .WithNullableInt("jlptLevel", command.JlptLevel);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new LearningTopicSummaryDto(
            reader.GetInt64(0),
            reader.GetString(1),
            reader.GetNullableString(2),
            reader.GetNullableInt32(3),
            reader.GetBoolean(4),
            reader.GetInt32(5),
            reader.GetFieldValue<DateTimeOffset>(6),
            reader.GetNullableString(7));
    }

    public async Task<bool> SetTopicPublishStatusAsync(
        long topicId,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Topics"
            SET "IsPublished" = @isPublished, "UpdatedAt" = NOW()
            WHERE "Id" = @topicId;
            """, connection);
        cmd.WithNullableBigInt("topicId", topicId).WithNullableBool("isPublished", isPublished);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<Result> DeleteDraftTopicAsync(long topicId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var checkCmd = new NpgsqlCommand(
            """SELECT "IsPublished" FROM public."Topics" WHERE "Id" = @topicId;""",
            connection);
        checkCmd.WithNullableBigInt("topicId", topicId);

        var scalar = await checkCmd.ExecuteScalarAsync(cancellationToken);
        if (scalar is null or DBNull)
        {
            return Result.Failure(new Error("Learning.NotFound", "Topic was not found."));
        }

        if (Convert.ToBoolean(scalar))
        {
            return Result.Failure(new Error("Learning.Conflict", "Unpublish the topic before deleting it."));
        }

        await using var deleteCmd = new NpgsqlCommand(
            """DELETE FROM public."Topics" WHERE "Id" = @topicId;""",
            connection);
        deleteCmd.WithNullableBigInt("topicId", topicId);
        await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<LearningLessonSummaryDto> CreateLessonAsync(
        CreateLearningLessonCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."Lessons" ("TopicId", "Title", "Description", "OrderIndex", "EstimatedMinutes", "IsPublished")
            VALUES (@topicId, @title, @description, @orderIndex, @estimatedMinutes, @isPublished)
            RETURNING "Id", "TopicId", "Title", "Description", "OrderIndex", "EstimatedMinutes", "IsPublished", "CreatedAt";
            """, connection);
        cmd
            .WithNullableBigInt("topicId", command.TopicId)
            .WithNullableText("title", command.Title.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableInt("orderIndex", command.OrderIndex)
            .WithNullableInt("estimatedMinutes", command.EstimatedMinutes)
            .WithNullableBool("isPublished", command.IsPublished);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return new LearningLessonSummaryDto(
            reader.GetInt64(0),
            reader.GetInt64(1),
            reader.GetString(2),
            reader.GetNullableString(3),
            reader.GetInt32(4),
            reader.GetInt32(5),
            reader.GetBoolean(6),
            0,
            0,
            false,
            reader.GetFieldValue<DateTimeOffset>(7));
    }

    public async Task<LearningLessonSummaryDto?> UpdateLessonAsync(
        long lessonId,
        UpdateLearningLessonCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Lessons"
            SET "Title" = COALESCE(@title, "Title"),
                "Description" = COALESCE(@description, "Description"),
                "OrderIndex" = COALESCE(@orderIndex, "OrderIndex"),
                "EstimatedMinutes" = COALESCE(@estimatedMinutes, "EstimatedMinutes")
            WHERE "Id" = @lessonId
            RETURNING "Id", "TopicId", "Title", "Description", "OrderIndex", "EstimatedMinutes", "IsPublished",
                      (SELECT COUNT(*)::int FROM public."LessonItems" li WHERE li."LessonId" = public."Lessons"."Id"),
                      "CreatedAt";
            """, connection);
        cmd
            .WithNullableBigInt("lessonId", lessonId)
            .WithNullableText("title", command.Title?.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableInt("orderIndex", command.OrderIndex)
            .WithNullableInt("estimatedMinutes", command.EstimatedMinutes);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new LearningLessonSummaryDto(
            reader.GetInt64(0),
            reader.GetInt64(1),
            reader.GetString(2),
            reader.GetNullableString(3),
            reader.GetInt32(4),
            reader.GetInt32(5),
            reader.GetBoolean(6),
            reader.GetInt32(7),
            0,
            false,
            reader.GetFieldValue<DateTimeOffset>(8));
    }

    public async Task<bool> SetLessonPublishStatusAsync(
        long lessonId,
        bool isPublished,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand(
            """UPDATE public."Lessons" SET "IsPublished" = @isPublished WHERE "Id" = @lessonId;""",
            connection);
        cmd.WithNullableBigInt("lessonId", lessonId).WithNullableBool("isPublished", isPublished);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<Result> DeleteDraftLessonAsync(long lessonId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var checkCmd = new NpgsqlCommand(
            """SELECT "IsPublished" FROM public."Lessons" WHERE "Id" = @lessonId;""",
            connection);
        checkCmd.WithNullableBigInt("lessonId", lessonId);

        var scalar = await checkCmd.ExecuteScalarAsync(cancellationToken);
        if (scalar is null or DBNull)
        {
            return Result.Failure(new Error("Learning.NotFound", "Lesson was not found."));
        }

        if (Convert.ToBoolean(scalar))
        {
            return Result.Failure(new Error("Learning.Conflict", "Unpublish the lesson before deleting it."));
        }

        await using var deleteCmd = new NpgsqlCommand(
            """DELETE FROM public."Lessons" WHERE "Id" = @lessonId;""",
            connection);
        deleteCmd.WithNullableBigInt("lessonId", lessonId);
        await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<LessonItemDetailDto>>> AddCatalogItemsToLessonAsync(
        long lessonId,
        AddLessonItemCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int nextOrder;
        await using (var orderCmd = new NpgsqlCommand("""
            SELECT COALESCE(MAX("OrderIndex"), -1) + 1 FROM public."LessonItems" WHERE "LessonId" = @lessonId;
            """, connection, transaction))
        {
            orderCmd.WithNullableBigInt("lessonId", lessonId);
            nextOrder = command.OrderIndex ?? Convert.ToInt32(await orderCmd.ExecuteScalarAsync(cancellationToken));
        }

        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."LessonItems"
                ("LessonId", "VocabularyId", "KanjiId", "SourceFolderId", "OrderIndex", "ExampleSentence", "ExampleTranslation")
            VALUES (@lessonId, @vocabId, @kanjiId, @sourceFolderId, @orderIndex, @exampleSentence, @exampleTranslation)
            ON CONFLICT DO NOTHING;
            """, connection, transaction))
        {
            insertCmd
                .WithNullableBigInt("lessonId", lessonId)
                .WithNullableBigInt("vocabId", command.VocabularyId)
                .WithNullableBigInt("kanjiId", command.KanjiId)
                .WithNullableBigInt("sourceFolderId", command.SourceFolderId)
                .WithNullableInt("orderIndex", nextOrder)
                .WithNullableText("exampleSentence", command.ExampleSentence?.Trim())
                .WithNullableText("exampleTranslation", command.ExampleTranslation?.Trim());
            await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        if (command.VocabularyId.HasValue && command.AutoExpandKanji)
        {
            await ExpandVocabularyKanjiIntoLessonAsync(
                connection,
                transaction,
                lessonId,
                command.VocabularyId.Value,
                command.SourceFolderId,
                nextOrder + 1,
                cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        var lesson = await readRepository.GetLessonDetailByIdAsync(lessonId, null, cancellationToken);
        return lesson is null
            ? Result.Failure<IReadOnlyList<LessonItemDetailDto>>(new Error("Learning.NotFound", "Lesson was not found."))
            : Result.Success(lesson.Items);
    }

    public async Task<bool> RemoveLessonItemAsync(long lessonItemId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand(
            """DELETE FROM public."LessonItems" WHERE "Id" = @lessonItemId;""",
            connection);
        cmd.WithNullableBigInt("lessonItemId", lessonItemId);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<MinigameSessionDto> RecordMinigameSessionAsync(
        int userId,
        RecordMinigameSessionCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."MinigameSessions" ("UserId", "GameType", "Score", "CorrectCount", "WrongCount", "DurationSeconds")
            VALUES (@userId, @gameType, @score, @correctCount, @wrongCount, @durationSeconds)
            RETURNING "Id", "CreatedAt";
            """, connection);
        cmd
            .WithNullableBigInt("userId", userId)
            .WithNullableText("gameType", EnumDatabaseMapper.ToDatabaseValue(command.GameType))
            .WithNullableInt("score", Math.Max(0, command.Score))
            .WithNullableInt("correctCount", Math.Max(0, command.CorrectCount))
            .WithNullableInt("wrongCount", Math.Max(0, command.WrongCount))
            .WithNullableInt("durationSeconds", Math.Max(0, command.DurationSeconds));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new MinigameSessionDto(
            reader.GetInt64(0),
            userId,
            command.GameType,
            Math.Max(0, command.Score),
            Math.Max(0, command.CorrectCount),
            Math.Max(0, command.WrongCount),
            Math.Max(0, command.DurationSeconds),
            reader.GetFieldValue<DateTimeOffset>(1));
    }

    public async Task<int> IngestLearningEvidenceBatchAsync(
        int userId,
        IReadOnlyList<LearningEvidenceInput> items,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var acceptedCount = 0;
        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.SkillCode) || string.IsNullOrWhiteSpace(item.QuestionMode))
            {
                continue;
            }

            await using var cmd = new NpgsqlCommand("""
                INSERT INTO public."LearningEvidence" (
                    "Id", "UserId", "SkillCode", "SourceType", "SourceCardId", "SourceAttemptId", "SourceQuestionId",
                    "SessionKey", "QuestionMode", "ItemType", "VocabularyId", "KanjiId", "StrokeCount",
                    "IsCorrect", "ResponseTimeMs", "Properties", "OccurredAt"
                )
                VALUES (
                    @id, @userId, @skillCode, @sourceType, @sourceCardId, @sourceAttemptId, @sourceQuestionId,
                    @sessionKey, @questionMode, @itemType, @vocabId, @kanjiId, @strokeCount,
                    @isCorrect, @responseTimeMs, COALESCE(@properties, '{}'::jsonb), @occurredAt
                )
                ON CONFLICT DO NOTHING;
                """, connection, transaction);

            cmd
                .WithUuid("id", item.Id ?? Guid.NewGuid())
                .WithNullableBigInt("userId", userId)
                .WithNullableText("skillCode", item.SkillCode.Trim())
                .WithNullableText("sourceType", EnumDatabaseMapper.ToDatabaseValue(item.SourceType))
                .WithNullableBigInt("sourceCardId", item.SourceCardId)
                .WithNullableBigInt("sourceAttemptId", item.SourceAttemptId)
                .WithNullableBigInt("sourceQuestionId", item.SourceQuestionId)
                .WithUuid("sessionKey", item.SessionKey)
                .WithNullableText("questionMode", item.QuestionMode.Trim())
                .WithNullableText("itemType", item.ItemType.HasValue ? EnumDatabaseMapper.ToDatabaseValue(item.ItemType.Value) : null)
                .WithNullableBigInt("vocabId", item.VocabularyId)
                .WithNullableBigInt("kanjiId", item.KanjiId)
                .WithNullableInt("strokeCount", item.StrokeCount)
                .WithNullableBool("isCorrect", item.IsCorrect)
                .WithNullableInt("responseTimeMs", item.ResponseTimeMs)
                .WithNullableJsonb("properties", item.PropertiesJson)
                .WithTimestamptzUtc("occurredAt", item.OccurredAt ?? DateTimeOffset.UtcNow);

            acceptedCount += await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return acceptedCount;
    }

    private static async Task SyncUnlockedLessonItemsToSrsAsync(
        NpgsqlConnection connection,
        int userId,
        long lessonId,
        int unlockedCount,
        CancellationToken cancellationToken)
    {
        var items = new List<(long LessonItemId, int? VocabularyId, int? KanjiId)>();
        await using (var cmd = new NpgsqlCommand("""
            SELECT "Id", "VocabularyId", "KanjiId"
            FROM public."LessonItems"
            WHERE "LessonId" = @lessonId
            ORDER BY "OrderIndex" ASC, "Id" ASC
            LIMIT @unlockedCount;
            """, connection))
        {
            cmd.WithNullableBigInt("lessonId", lessonId).WithNullableInt("unlockedCount", unlockedCount);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add((
                    reader.GetInt64(0),
                    reader.IsDBNull(1) ? null : Convert.ToInt32(reader.GetInt64(1)),
                    reader.IsDBNull(2) ? null : Convert.ToInt32(reader.GetInt64(2))));
            }
        }

        var vocabIds = items.Where(i => i.VocabularyId.HasValue).Select(i => i.VocabularyId!.Value).Distinct().ToArray();
        var kanjiIds = items.Where(i => i.KanjiId.HasValue).Select(i => i.KanjiId!.Value).Distinct().ToArray();
        await SrsRepository.EnsureSrsCardsExistAsync(connection, userId, vocabIds, kanjiIds, initialBoxLevel: 1, cancellationToken);
        await SrsRepository.LinkLessonItemsToSrsCardsAsync(connection, userId, items, cancellationToken);
    }

    private static async Task ExpandVocabularyKanjiIntoLessonAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        long lessonId,
        long vocabularyId,
        long? sourceFolderId,
        int startOrderIndex,
        CancellationToken cancellationToken)
    {
        var kanjiIds = new List<int>();
        await using (var selectCmd = new NpgsqlCommand("""
            SELECT "KanjiId" FROM public."KanjiComponents"
            WHERE "VocabularyId" = @vocabId
            ORDER BY "Order" ASC;
            """, connection, transaction))
        {
            selectCmd.WithNullableInt("vocabId", (int)vocabularyId);
            await using var reader = await selectCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                kanjiIds.Add(reader.GetInt32(0));
            }
        }

        var order = startOrderIndex;
        foreach (var kanjiId in kanjiIds)
        {
            await using var insertCmd = new NpgsqlCommand("""
                INSERT INTO public."LessonItems" ("LessonId", "KanjiId", "SourceFolderId", "OrderIndex")
                VALUES (@lessonId, @kanjiId, @sourceFolderId, @orderIndex)
                ON CONFLICT DO NOTHING;
                """, connection, transaction);
            insertCmd
                .WithNullableBigInt("lessonId", lessonId)
                .WithNullableBigInt("kanjiId", kanjiId)
                .WithNullableBigInt("sourceFolderId", sourceFolderId)
                .WithNullableInt("orderIndex", order++);
            await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

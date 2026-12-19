using System.Text.Json;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Assessment;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Assessment;

public sealed class AssessmentReadRepository(IDatabaseConnectionFactory connectionFactory)
    : IAssessmentReadRepository
{
    public async Task<IReadOnlyList<QuizModeDto>> GetAllQuizModesAsync(
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            SELECT "Id", "ModeCode", "ModeName", "Description", "IsActive"
            FROM public."QuizModes"
            WHERE "IsActive" = TRUE
            ORDER BY "Id" ASC;
            """, connection);

        var modes = new List<QuizModeDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            modes.Add(new QuizModeDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetBoolean(4)));
        }

        return modes;
    }

    public async Task<PagedResult<QuizSummaryDto>> SearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<QuizSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        bool? publicFilter = query.Visibility switch
        {
            AssessmentVisibilityFilter.PublicOnly => true,
            AssessmentVisibilityFilter.PrivateOnly => false,
            _ => null
        };
        int? creatorFilter = query.MineOnly ? query.CurrentUserId : null;

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Quizzes" q
            WHERE (@keyword IS NULL OR q."Title" ILIKE @keyword OR COALESCE(q."Description", '') ILIKE @keyword)
              AND (@isPublic IS NULL OR q."IsPublic" = @isPublic)
              AND (@creatorId IS NULL OR q."CreatorId" = @creatorId);
            """, connection))
        {
            countCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableBool("isPublic", publicFilter)
                .WithNullableInt("creatorId", creatorFilter);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<QuizSummaryDto>([], 0, page, pageSize);
        }

        var quizzes = new List<QuizSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand("""
            SELECT
                q."Id", q."Title", q."Description", COALESCE(m."ModeName", 'Quiz'),
                q."TimeLimitInSeconds", q."IsPublic", q."CreatedAt",
                q."CreatorId", COALESCE(NULLIF(u."FullName", ''), u."Username"),
                q."QuizModeId",
                (SELECT COUNT(*)::int FROM public."QuizAttempts" qa WHERE qa."QuizId" = q."Id")
            FROM public."Quizzes" q
            LEFT JOIN public."QuizModes" m ON m."Id" = q."QuizModeId"
            LEFT JOIN public."Users" u ON u."Id" = q."CreatorId"
            WHERE (@keyword IS NULL OR q."Title" ILIKE @keyword OR COALESCE(q."Description", '') ILIKE @keyword)
              AND (@isPublic IS NULL OR q."IsPublic" = @isPublic)
              AND (@creatorId IS NULL OR q."CreatorId" = @creatorId)
            ORDER BY q."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableBool("isPublic", publicFilter)
                .WithNullableInt("creatorId", creatorFilter)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                quizzes.Add(new QuizSummaryDto(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetNullableString(2),
                    reader.GetString(3),
                    reader.GetInt32(4),
                    reader.GetBoolean(5),
                    reader.GetDateTime(6),
                    reader.GetInt32(7),
                    reader.GetNullableString(8),
                    reader.GetInt32(9),
                    reader.GetInt32(10)));
            }
        }

        return new PagedResult<QuizSummaryDto>(quizzes, totalCount, page, pageSize);
    }

    public async Task<QuizDetailDto?> GetQuizDetailWithQuestionsAsync(
        int quizId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        QuizDetailDto? header = null;

        await using (var cmd = new NpgsqlCommand("""
            SELECT
                q."Id", q."CreatorId", COALESCE(NULLIF(u."FullName", ''), u."Username"),
                q."QuizModeId", COALESCE(m."ModeName", 'Quiz'),
                q."Title", q."Description", q."TimeLimitInSeconds", q."IsPublic", q."CreatedAt"
            FROM public."Quizzes" q
            LEFT JOIN public."Users" u ON u."Id" = q."CreatorId"
            LEFT JOIN public."QuizModes" m ON m."Id" = q."QuizModeId"
            WHERE q."Id" = @quizId;
            """, connection))
        {
            cmd.WithNullableInt("quizId", quizId);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                header = new QuizDetailDto(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetNullableString(2),
                    reader.GetInt32(3),
                    reader.GetString(4),
                    reader.GetString(5),
                    reader.GetNullableString(6),
                    reader.GetInt32(7),
                    reader.GetBoolean(8),
                    reader.GetDateTime(9),
                    []);
            }
        }

        if (header is null)
        {
            return null;
        }

        var staticQuestions = await FetchStaticQuizQuestionsAsync(connection, quizId, cancellationToken);
        var questions = staticQuestions.Count > 0
            ? staticQuestions
            : await GenerateDynamicQuizQuestionsAsync(connection, header.Description, cancellationToken);

        return header with { Questions = questions };
    }

    public async Task<IReadOnlyList<QuizAttemptDto>> GetQuizAttemptHistoryAsync(
        int quizId,
        int? userIdFilter,
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            SELECT
                qa."Id", qa."QuizId", qa."UserId", COALESCE(NULLIF(u."FullName", ''), u."Username"),
                qa."CorrectAnswersCount", qa."TotalQuestionsCount", qa."AccuracyPercentage",
                qa."TimeSpentInSeconds", qa."CreatedAt"
            FROM public."QuizAttempts" qa
            LEFT JOIN public."Users" u ON u."Id" = qa."UserId"
            WHERE qa."QuizId" = @quizId
              AND (@userId IS NULL OR qa."UserId" = @userId)
            ORDER BY qa."CreatedAt" DESC
            LIMIT @limit;
            """, connection);
        cmd
            .WithNullableInt("quizId", quizId)
            .WithNullableInt("userId", userIdFilter)
            .WithNullableInt("limit", limit);

        var attempts = new List<QuizAttemptDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            attempts.Add(new QuizAttemptDto(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetInt32(2),
                reader.GetNullableString(3),
                reader.GetInt32(4),
                reader.GetInt32(5),
                reader.GetDecimal(6),
                reader.GetInt32(7),
                reader.GetDateTime(8)));
        }

        return attempts;
    }

    public async Task<PagedResult<ExamSummaryDto>> SearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<ExamSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? jlptFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;
        bool? publicFilter = query.Visibility switch
        {
            AssessmentVisibilityFilter.PublicOnly => true,
            AssessmentVisibilityFilter.PrivateOnly => false,
            _ => null
        };
        long? creatorFilter = query.MineOnly ? query.CurrentUserId : null;

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Exams" e
            WHERE (@includeDeleted = TRUE OR e."IsDeleted" = FALSE)
              AND (@keyword IS NULL OR e."Title" ILIKE @keyword OR COALESCE(e."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR e."JlptLevel" = @jlptLevel)
              AND (@isPublic IS NULL OR e."IsPublic" = @isPublic)
              AND (@creatorId IS NULL OR e."CreatorId" = @creatorId);
            """, connection))
        {
            countCmd
                .WithNullableBool("includeDeleted", query.IncludeDeleted)
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableBool("isPublic", publicFilter)
                .WithNullableBigInt("creatorId", creatorFilter);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<ExamSummaryDto>([], 0, page, pageSize);
        }

        var exams = new List<ExamSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand("""
            SELECT
                e."Id", e."Title", e."Description", e."JlptLevel", e."TimeLimitInSeconds", e."IsPublic",
                (SELECT COUNT(*)::int FROM public."ExamQuestions" q WHERE q."ExamId" = e."Id"),
                e."CreatedAt", e."CreatorId",
                COALESCE(NULLIF(u."FullName", ''), u."Username"),
                (SELECT COUNT(*)::int FROM public."ExamAttempts" a WHERE a."ExamId" = e."Id"),
                e."IsDeleted"
            FROM public."Exams" e
            LEFT JOIN public."Users" u ON u."Id" = e."CreatorId"
            WHERE (@includeDeleted = TRUE OR e."IsDeleted" = FALSE)
              AND (@keyword IS NULL OR e."Title" ILIKE @keyword OR COALESCE(e."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR e."JlptLevel" = @jlptLevel)
              AND (@isPublic IS NULL OR e."IsPublic" = @isPublic)
              AND (@creatorId IS NULL OR e."CreatorId" = @creatorId)
            ORDER BY e."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableBool("includeDeleted", query.IncludeDeleted)
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableBool("isPublic", publicFilter)
                .WithNullableBigInt("creatorId", creatorFilter)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                exams.Add(new ExamSummaryDto(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetNullableString(2),
                    reader.GetNullableInt32(3),
                    reader.GetNullableInt32(4),
                    reader.GetBoolean(5),
                    reader.GetInt32(6),
                    reader.GetFieldValue<DateTimeOffset>(7),
                    reader.GetInt64(8),
                    reader.GetNullableString(9),
                    reader.GetInt32(10),
                    reader.GetBoolean(11)));
            }
        }

        return new PagedResult<ExamSummaryDto>(exams, totalCount, page, pageSize);
    }

    public async Task<ExamDetailDto?> GetExamDetailByIdAsync(
        long examId,
        bool includeAnswers,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        ExamDetailDto? header = null;

        await using (var cmd = new NpgsqlCommand("""
            SELECT
                e."Id", e."CreatorId", COALESCE(NULLIF(u."FullName", ''), u."Username"),
                e."Title", e."Description", e."JlptLevel", e."TimeLimitInSeconds",
                e."IsPublic", e."IsDeleted", e."CreatedAt"
            FROM public."Exams" e
            LEFT JOIN public."Users" u ON u."Id" = e."CreatorId"
            WHERE e."Id" = @examId;
            """, connection))
        {
            cmd.WithNullableBigInt("examId", examId);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                header = new ExamDetailDto(
                    reader.GetInt64(0),
                    reader.GetInt64(1),
                    reader.GetNullableString(2),
                    reader.GetString(3),
                    reader.GetNullableString(4),
                    reader.GetNullableInt32(5),
                    reader.GetNullableInt32(6),
                    reader.GetBoolean(7),
                    reader.GetBoolean(8),
                    reader.GetFieldValue<DateTimeOffset>(9),
                    []);
            }
        }

        if (header is null)
        {
            return null;
        }

        var questions = await FetchExamQuestionsAsync(connection, examId, includeAnswers, cancellationToken);
        return header with { Questions = questions };
    }

    public async Task<ExamAttemptDetailDto?> GetExamAttemptDetailAsync(
        long attemptId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        ExamAttemptDetailDto? header = null;

        await using (var cmd = new NpgsqlCommand("""
            SELECT
                a."Id", a."ExamId", e."Title", a."UserId",
                a."AccuracyPercentage", a."TimeSpentInSeconds",
                a."CorrectAnswersCount", a."TotalQuestionsCount", a."CreatedAt"
            FROM public."ExamAttempts" a
            LEFT JOIN public."Exams" e ON e."Id" = a."ExamId"
            WHERE a."Id" = @attemptId AND (@isAdmin = TRUE OR a."UserId" = @userId);
            """, connection))
        {
            cmd
                .WithNullableBigInt("attemptId", attemptId)
                .WithNullableBool("isAdmin", isAdmin)
                .WithNullableBigInt("userId", requesterUserId);
            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                header = new ExamAttemptDetailDto(
                    reader.GetInt64(0),
                    reader.GetInt64(1),
                    reader.GetNullableString(2),
                    reader.GetInt64(3),
                    reader.GetDouble(4),
                    reader.GetInt32(5),
                    reader.GetInt32(6),
                    reader.GetInt32(7),
                    reader.GetFieldValue<DateTimeOffset>(8),
                    []);
            }
        }

        if (header is null)
        {
            return null;
        }

        var answers = new List<ExamAttemptAnswerDto>();
        await using (var ansCmd = new NpgsqlCommand("""
            SELECT ans."QuestionId", ans."SelectedAnswer", q."CorrectAnswer", ans."IsCorrect", q."Explanation"
            FROM public."ExamAttemptAnswers" ans
            INNER JOIN public."ExamQuestions" q ON q."Id" = ans."QuestionId"
            WHERE ans."AttemptId" = @attemptId
            ORDER BY q."OrderIndex" ASC, ans."Id" ASC;
            """, connection))
        {
            ansCmd.WithNullableBigInt("attemptId", attemptId);
            await using var reader = await ansCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                answers.Add(new ExamAttemptAnswerDto(
                    reader.GetInt64(0),
                    reader.GetNullableString(1),
                    reader.GetString(2),
                    reader.GetBoolean(3),
                    reader.GetNullableString(4)));
            }
        }

        return header with { Answers = answers };
    }

    public async Task<IReadOnlyList<ExamAttemptSummaryDto>> GetUserExamAttemptHistoryAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            SELECT
                a."Id", a."ExamId", e."Title", a."UserId",
                a."AccuracyPercentage", a."TimeSpentInSeconds",
                a."CorrectAnswersCount", a."TotalQuestionsCount", a."CreatedAt"
            FROM public."ExamAttempts" a
            LEFT JOIN public."Exams" e ON e."Id" = a."ExamId"
            WHERE a."UserId" = @userId
            ORDER BY a."CreatedAt" DESC
            LIMIT @limit;
            """, connection);
        cmd.WithNullableBigInt("userId", userId).WithNullableInt("limit", limit);

        var attempts = new List<ExamAttemptSummaryDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            attempts.Add(new ExamAttemptSummaryDto(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetNullableString(2),
                reader.GetInt64(3),
                reader.GetDouble(4),
                reader.GetInt32(5),
                reader.GetInt32(6),
                reader.GetInt32(7),
                reader.GetFieldValue<DateTimeOffset>(8)));
        }

        return attempts;
    }

    private static async Task<IReadOnlyList<QuizQuestionDto>> FetchStaticQuizQuestionsAsync(
        NpgsqlConnection connection,
        int quizId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT "Id", "VocabularyId", "QuestionText", "OptionsJson"::text, "CorrectAnswer"
            FROM public."QuizQuestions"
            WHERE "QuizId" = @quizId
            ORDER BY "Id" ASC;
            """, connection);
        cmd.WithNullableInt("quizId", quizId);

        var items = new List<QuizQuestionDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new QuizQuestionDto(
                reader.GetInt32(0),
                reader.GetNullableInt32(1),
                null,
                reader.GetString(2),
                null,
                ParseStringArrayJson(reader.GetString(3)),
                reader.GetString(4)));
        }

        return items;
    }

    private static async Task<IReadOnlyList<QuizQuestionDto>> GenerateDynamicQuizQuestionsAsync(
        NpgsqlConnection connection,
        string? descriptionJson,
        CancellationToken cancellationToken)
    {
        var (vocabIds, kanjiIds) = ExtractQuizConfigIds(descriptionJson);
        if (vocabIds.Length == 0 && kanjiIds.Length == 0)
        {
            return [];
        }

        var questions = new List<QuizQuestionDto>();
        var sequence = 1;

        if (vocabIds.Length > 0)
        {
            var rows = new List<(int Id, string Word, string? Pronunciation, string Meaning)>();
            await using var cmd = new NpgsqlCommand("""
                SELECT "Id", "Word", "Pronunciation", "Meaning"
                FROM public."Vocabularies"
                WHERE "Id" = ANY(@vocabIds);
                """, connection);
            cmd.WithIntArray("vocabIds", vocabIds);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add((reader.GetInt32(0), reader.GetString(1), reader.GetNullableString(2), reader.GetString(3)));
            }

            var meaningPool = rows.Select(r => r.Meaning).Where(m => !string.IsNullOrWhiteSpace(m)).Distinct().ToList();
            foreach (var row in rows)
            {
                var options = BuildFourChoiceOptions(row.Meaning, meaningPool);
                questions.Add(new QuizQuestionDto(sequence++, row.Id, null, row.Word, row.Pronunciation, options, row.Meaning));
            }
        }

        if (kanjiIds.Length > 0)
        {
            var rows = new List<(int Id, string Character, string AmHanViet, string Meaning)>();
            await using var cmd = new NpgsqlCommand("""
                SELECT "Id", "Character", "AmHanViet", "Meaning"
                FROM public."Kanji"
                WHERE "Id" = ANY(@kanjiIds);
                """, connection);
            cmd.WithIntArray("kanjiIds", kanjiIds);

            await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                rows.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
            }

            var meaningPool = rows.Select(r => r.Meaning).Where(m => !string.IsNullOrWhiteSpace(m)).Distinct().ToList();
            foreach (var row in rows)
            {
                var options = BuildFourChoiceOptions(row.Meaning, meaningPool);
                questions.Add(new QuizQuestionDto(sequence++, null, row.Id, row.Character, row.AmHanViet, options, row.Meaning));
            }
        }

        return questions;
    }

    private static async Task<IReadOnlyList<ExamQuestionDto>> FetchExamQuestionsAsync(
        NpgsqlConnection connection,
        long examId,
        bool includeAnswers,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT "Id", "ExamId", "QuestionType", "QuestionText", "PassageText",
                   "OptionsJson"::text, "CorrectAnswer", "Explanation", "OrderIndex"
            FROM public."ExamQuestions"
            WHERE "ExamId" = @examId
            ORDER BY "OrderIndex" ASC, "Id" ASC;
            """, connection);
        cmd.WithNullableBigInt("examId", examId);

        var items = new List<ExamQuestionDto>();
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new ExamQuestionDto(
                reader.GetInt64(0),
                reader.GetInt64(1),
                EnumDatabaseMapper.ParseExamQuestionType(reader.GetString(2)),
                reader.GetNullableString(3),
                reader.GetNullableString(4),
                ParseStringArrayJson(reader.GetString(5)),
                includeAnswers ? reader.GetString(6) : null,
                includeAnswers ? reader.GetNullableString(7) : null,
                reader.GetInt32(8)));
        }

        return items;
    }

    private static (int[] VocabIds, int[] KanjiIds) ExtractQuizConfigIds(string? rawDescription)
    {
        if (string.IsNullOrWhiteSpace(rawDescription) || !rawDescription.TrimStart().StartsWith('{'))
        {
            return ([], []);
        }

        try
        {
            using var doc = JsonDocument.Parse(rawDescription);
            var vocabIds = ReadIntArrayProperty(doc.RootElement, "vocabIds");
            var kanjiIds = ReadIntArrayProperty(doc.RootElement, "kanjiIds");
            return (vocabIds, kanjiIds);
        }
        catch (JsonException)
        {
            return ([], []);
        }
    }

    private static int[] ReadIntArrayProperty(JsonElement root, string propertyName)
    {
        if (!root.TryGetProperty(propertyName, out var prop) || prop.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var result = new List<int>();
        foreach (var element in prop.EnumerateArray())
        {
            if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out var id))
            {
                result.Add(id);
            }
        }

        return [.. result.Distinct()];
    }

    private static IReadOnlyList<string> BuildFourChoiceOptions(string correctAnswer, List<string> pool)
    {
        var distractors = pool
            .Where(item => !string.Equals(item, correctAnswer, StringComparison.OrdinalIgnoreCase))
            .OrderBy(_ => Random.Shared.Next())
            .Take(3)
            .ToList();

        distractors.Add(correctAnswer);
        return distractors.OrderBy(_ => Random.Shared.Next()).ToList();
    }

    private static IReadOnlyList<string> ParseStringArrayJson(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}

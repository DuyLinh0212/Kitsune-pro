using System.Text.Json;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Assessment;
using Kitsune.Domain.Enums;
using Kitsune.Domain.Modules.Assessment;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Assessment;

public sealed class AssessmentWriteRepository(
    IDatabaseConnectionFactory connectionFactory,
    IAssessmentReadRepository readRepository) : IAssessmentWriteRepository
{
    public async Task<QuizDetailDto> CreateQuizDefinitionAsync(
        int creatorUserId,
        CreateQuizCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int quizId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Quizzes" ("CreatorId", "QuizModeId", "Title", "Description", "TimeLimitInSeconds", "IsPublic")
            VALUES (@creatorId, @quizModeId, @title, @description, @timeLimit, @isPublic)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableInt("creatorId", creatorUserId)
                .WithNullableInt("quizModeId", command.QuizModeId)
                .WithNullableText("title", command.Title.Trim())
                .WithNullableText("description", command.Description)
                .WithNullableInt("timeLimit", Math.Max(0, command.TimeLimitInSeconds))
                .WithNullableBool("isPublic", command.IsPublic);
            quizId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        await InsertQuizSourcesInTransactionAsync(connection, transaction, quizId, command, cancellationToken);
        await InsertQuizQuestionsInTransactionAsync(connection, transaction, quizId, command.Questions, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return (await readRepository.GetQuizDetailWithQuestionsAsync(quizId, cancellationToken))!;
    }

    public async Task<bool> SetQuizVisibilityAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Quizzes"
            SET "IsPublic" = @isPublic
            WHERE "Id" = @quizId AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection);
        cmd
            .WithNullableBool("isPublic", isPublic)
            .WithNullableInt("quizId", quizId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableInt("userId", requesterUserId);

        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteQuizSafelyAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var detachPostsCmd = new NpgsqlCommand("""
            UPDATE public."Posts"
            SET "QuizId" = NULL
            WHERE "QuizId" = @quizId
              AND EXISTS (
                  SELECT 1 FROM public."Quizzes" q
                  WHERE q."Id" = @quizId AND (@isAdmin = TRUE OR q."CreatorId" = @userId)
              );
            """, connection, transaction))
        {
            detachPostsCmd
                .WithNullableInt("quizId", quizId)
                .WithNullableBool("isAdmin", isAdmin)
                .WithNullableInt("userId", requesterUserId);
            await detachPostsCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        int deletedRows;
        await using (var deleteCmd = new NpgsqlCommand("""
            DELETE FROM public."Quizzes"
            WHERE "Id" = @quizId AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection, transaction))
        {
            deleteCmd
                .WithNullableInt("quizId", quizId)
                .WithNullableBool("isAdmin", isAdmin)
                .WithNullableInt("userId", requesterUserId);
            deletedRows = await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deletedRows > 0;
    }

    public async Task<QuizAttemptDto?> SubmitQuizAttemptAndUpdateStatsAsync(
        int quizId,
        int userId,
        SubmitQuizAttemptCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var existsCmd = new NpgsqlCommand(
            """SELECT EXISTS(SELECT 1 FROM public."Quizzes" WHERE "Id" = @quizId);""",
            connection,
            transaction))
        {
            existsCmd.WithNullableInt("quizId", quizId);
            if (!Convert.ToBoolean(await existsCmd.ExecuteScalarAsync(cancellationToken)))
            {
                return null;
            }
        }

        var accuracy = Math.Round((decimal)command.CorrectAnswersCount * 100m / command.TotalQuestionsCount, 2);

        int attemptId;
        DateTime createdAt;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."QuizAttempts"
                ("UserId", "QuizId", "CorrectAnswersCount", "TotalQuestionsCount", "AccuracyPercentage", "TimeSpentInSeconds")
            VALUES (@userId, @quizId, @correctCount, @totalCount, @accuracy, @timeSpent)
            RETURNING "Id", "CreatedAt";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableInt("userId", userId)
                .WithNullableInt("quizId", quizId)
                .WithNullableInt("correctCount", command.CorrectAnswersCount)
                .WithNullableInt("totalCount", command.TotalQuestionsCount)
                .WithNumeric("accuracy", accuracy)
                .WithNullableInt("timeSpent", Math.Max(0, command.TimeSpentInSeconds));

            await using var reader = await insertCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            attemptId = reader.GetInt32(0);
            createdAt = reader.GetDateTime(1);
        }

        await using (var statsCmd = new NpgsqlCommand("""
            INSERT INTO public."UserQuizStats"
                ("UserId", "TotalAttempts", "TotalCorrectAnswers", "TotalQuestionsAnswered", "AverageAccuracy")
            VALUES (@userId, 1, @correctCount, @totalCount, @accuracy)
            ON CONFLICT ("UserId") DO UPDATE
            SET "TotalAttempts" = public."UserQuizStats"."TotalAttempts" + 1,
                "TotalCorrectAnswers" = public."UserQuizStats"."TotalCorrectAnswers" + EXCLUDED."TotalCorrectAnswers",
                "TotalQuestionsAnswered" = public."UserQuizStats"."TotalQuestionsAnswered" + EXCLUDED."TotalQuestionsAnswered",
                "AverageAccuracy" = ROUND(
                    (public."UserQuizStats"."TotalCorrectAnswers" + EXCLUDED."TotalCorrectAnswers")::numeric * 100
                    / NULLIF(public."UserQuizStats"."TotalQuestionsAnswered" + EXCLUDED."TotalQuestionsAnswered", 0), 2);
            """, connection, transaction))
        {
            statsCmd
                .WithNullableInt("userId", userId)
                .WithNullableInt("correctCount", command.CorrectAnswersCount)
                .WithNullableInt("totalCount", command.TotalQuestionsCount)
                .WithNumeric("accuracy", accuracy);
            await statsCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return new QuizAttemptDto(
            attemptId,
            quizId,
            userId,
            null,
            command.CorrectAnswersCount,
            command.TotalQuestionsCount,
            accuracy,
            Math.Max(0, command.TimeSpentInSeconds),
            createdAt);
    }

    public async Task<ExamDetailDto> CreateExamWithQuestionsAsync(
        int creatorUserId,
        CreateExamCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        long examId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Exams" ("CreatorId", "Title", "Description", "JlptLevel", "TimeLimitInSeconds", "IsPublic")
            VALUES (@creatorId, @title, @description, @jlptLevel, @timeLimit, @isPublic)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableBigInt("creatorId", creatorUserId)
                .WithNullableText("title", command.Title.Trim())
                .WithNullableText("description", command.Description?.Trim())
                .WithNullableInt("jlptLevel", command.JlptLevel)
                .WithNullableInt("timeLimit", command.TimeLimitInSeconds)
                .WithNullableBool("isPublic", command.IsPublic);
            examId = Convert.ToInt64(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        var order = 0;
        foreach (var question in command.Questions)
        {
            await using var qCmd = new NpgsqlCommand("""
                INSERT INTO public."ExamQuestions"
                    ("ExamId", "QuestionType", "QuestionText", "PassageText", "OptionsJson", "CorrectAnswer", "Explanation", "OrderIndex")
                VALUES (@examId, @questionType, @questionText, @passageText, @optionsJson, @correctAnswer, @explanation, @orderIndex);
                """, connection, transaction);
            qCmd
                .WithNullableBigInt("examId", examId)
                .WithNullableText("questionType", EnumDatabaseMapper.ToDatabaseValue(question.QuestionType))
                .WithNullableText("questionText", question.QuestionText?.Trim())
                .WithNullableText("passageText", question.PassageText?.Trim())
                .WithNullableJsonb("optionsJson", JsonSerializer.Serialize(question.Options))
                .WithNullableText("correctAnswer", question.CorrectAnswer.Trim())
                .WithNullableText("explanation", question.Explanation?.Trim())
                .WithNullableInt("orderIndex", question.OrderIndex > 0 ? question.OrderIndex : order++);
            await qCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return (await readRepository.GetExamDetailByIdAsync(examId, includeAnswers: true, cancellationToken))!;
    }

    public async Task<ExamDetailDto?> UpdateExamMetadataAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        UpdateExamMetadataCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Exams"
            SET "Title" = COALESCE(@title, "Title"),
                "Description" = COALESCE(@description, "Description"),
                "JlptLevel" = COALESCE(@jlptLevel, "JlptLevel"),
                "TimeLimitInSeconds" = COALESCE(@timeLimit, "TimeLimitInSeconds"),
                "IsPublic" = COALESCE(@isPublic, "IsPublic")
            WHERE "Id" = @examId AND "IsDeleted" = FALSE AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection);
        cmd
            .WithNullableBigInt("examId", examId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableBigInt("userId", requesterUserId)
            .WithNullableText("title", command.Title?.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableInt("jlptLevel", command.JlptLevel)
            .WithNullableInt("timeLimit", command.TimeLimitInSeconds)
            .WithNullableBool("isPublic", command.IsPublic);

        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0
            ? await readRepository.GetExamDetailByIdAsync(examId, includeAnswers: true, cancellationToken)
            : null;
    }

    public async Task<bool> SetExamVisibilityAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Exams"
            SET "IsPublic" = @isPublic
            WHERE "Id" = @examId AND "IsDeleted" = FALSE AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection);
        cmd
            .WithNullableBool("isPublic", isPublic)
            .WithNullableBigInt("examId", examId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableBigInt("userId", requesterUserId);

        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> SoftDeleteExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Exams"
            SET "IsDeleted" = TRUE, "DeletedAt" = NOW()
            WHERE "Id" = @examId AND "IsDeleted" = FALSE AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection);
        cmd
            .WithNullableBigInt("examId", examId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableBigInt("userId", requesterUserId);

        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> RestoreExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Exams"
            SET "IsDeleted" = FALSE, "DeletedAt" = NULL
            WHERE "Id" = @examId AND "IsDeleted" = TRUE AND (@isAdmin = TRUE OR "CreatorId" = @userId);
            """, connection);
        cmd
            .WithNullableBigInt("examId", examId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableBigInt("userId", requesterUserId);

        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> PermanentlyDeleteExamAsync(
        long examId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand(
            """DELETE FROM public."Exams" WHERE "Id" = @examId;""",
            connection);
        cmd.WithNullableBigInt("examId", examId);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<ExamAttemptDetailDto?> GradeAndSaveExamAttemptAsync(
        long examId,
        int userId,
        SubmitExamAttemptCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (answerKeys, explanationsByQuestionId) = await FetchExamAnswerKeysAsync(connection, examId, cancellationToken);
        if (answerKeys.Count == 0)
        {
            return null;
        }

        var submitted = command.Answers
            .Select(item => new ExamSubmittedAnswer(item.QuestionId, item.SelectedAnswer))
            .ToList();
        var graded = ExamAnswerGrader.GradeExamSubmission(answerKeys, submitted);
        var safeTimeSpent = Math.Max(0, command.TimeSpentInSeconds);

        var (attemptId, createdAt) = await PersistGradedExamAttemptAsync(
            connection,
            examId,
            userId,
            safeTimeSpent,
            graded,
            cancellationToken);

        var answerDtos = graded.GradedAnswers
            .Select(ans => new ExamAttemptAnswerDto(
                ans.QuestionId,
                ans.SelectedAnswer,
                ans.CorrectAnswer,
                ans.IsCorrect,
                explanationsByQuestionId.GetValueOrDefault(ans.QuestionId)))
            .ToList();

        return new ExamAttemptDetailDto(
            attemptId,
            examId,
            null,
            userId,
            graded.AccuracyPercentage,
            safeTimeSpent,
            graded.CorrectAnswersCount,
            graded.TotalQuestionsCount,
            createdAt,
            answerDtos);
    }

    private static async Task<(List<ExamQuestionAnswerKey> Keys, Dictionary<long, string?> Explanations)>
        FetchExamAnswerKeysAsync(
            NpgsqlConnection connection,
            long examId,
            CancellationToken cancellationToken)
    {
        var answerKeys = new List<ExamQuestionAnswerKey>();
        var explanationsByQuestionId = new Dictionary<long, string?>();

        await using var qCmd = new NpgsqlCommand("""
            SELECT q."Id", q."QuestionType", q."CorrectAnswer", q."Explanation"
            FROM public."ExamQuestions" q
            INNER JOIN public."Exams" e ON e."Id" = q."ExamId"
            WHERE q."ExamId" = @examId AND e."IsDeleted" = FALSE
            ORDER BY q."OrderIndex" ASC, q."Id" ASC;
            """, connection);
        qCmd.WithNullableBigInt("examId", examId);

        await using var reader = await qCmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var qId = reader.GetInt64(0);
            answerKeys.Add(new ExamQuestionAnswerKey(
                qId,
                EnumDatabaseMapper.ParseExamQuestionType(reader.GetString(1)),
                reader.GetString(2)));
            explanationsByQuestionId[qId] = reader.GetNullableString(3);
        }

        return (answerKeys, explanationsByQuestionId);
    }

    private static async Task<(long AttemptId, DateTimeOffset CreatedAt)> PersistGradedExamAttemptAsync(
        NpgsqlConnection connection,
        long examId,
        int userId,
        int safeTimeSpent,
        GradedExamSummary graded,
        CancellationToken cancellationToken)
    {
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        long attemptId;
        DateTimeOffset createdAt;
        await using (var insertAttemptCmd = new NpgsqlCommand("""
            INSERT INTO public."ExamAttempts"
                ("ExamId", "UserId", "AccuracyPercentage", "TimeSpentInSeconds", "CorrectAnswersCount", "TotalQuestionsCount")
            VALUES (@examId, @userId, @accuracy, @timeSpent, @correctCount, @totalCount)
            RETURNING "Id", "CreatedAt";
            """, connection, transaction))
        {
            insertAttemptCmd
                .WithNullableBigInt("examId", examId)
                .WithNullableBigInt("userId", userId)
                .WithDouble("accuracy", graded.AccuracyPercentage)
                .WithNullableInt("timeSpent", safeTimeSpent)
                .WithNullableInt("correctCount", graded.CorrectAnswersCount)
                .WithNullableInt("totalCount", graded.TotalQuestionsCount);

            await using var reader = await insertAttemptCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            attemptId = reader.GetInt64(0);
            createdAt = reader.GetFieldValue<DateTimeOffset>(1);
        }

        foreach (var gradedAnswer in graded.GradedAnswers)
        {
            await using var insertAnswerCmd = new NpgsqlCommand("""
                INSERT INTO public."ExamAttemptAnswers" ("AttemptId", "QuestionId", "SelectedAnswer", "IsCorrect")
                VALUES (@attemptId, @questionId, @selectedAnswer, @isCorrect);
                """, connection, transaction);
            insertAnswerCmd
                .WithNullableBigInt("attemptId", attemptId)
                .WithNullableBigInt("questionId", gradedAnswer.QuestionId)
                .WithNullableText("selectedAnswer", gradedAnswer.SelectedAnswer)
                .WithNullableBool("isCorrect", gradedAnswer.IsCorrect);
            await insertAnswerCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return (attemptId, createdAt);
    }

    private static async Task InsertQuizSourcesInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int quizId,
        CreateQuizCommand command,
        CancellationToken cancellationToken)
    {
        if (command.SourceFolderIds is { Count: > 0 })
        {
            foreach (var folderId in command.SourceFolderIds.Distinct())
            {
                await using var cmd = new NpgsqlCommand("""
                    INSERT INTO public."QuizSources" ("QuizId", "FolderId", "MaxQuestions")
                    VALUES (@quizId, @folderId, 20);
                    """, connection, transaction);
                cmd.WithNullableInt("quizId", quizId).WithNullableInt("folderId", folderId);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }
        }

        if (command.SourceVocabularyIds is { Count: > 0 })
        {
            foreach (var vocabId in command.SourceVocabularyIds.Distinct())
            {
                await using var cmd = new NpgsqlCommand("""
                    INSERT INTO public."QuizSources" ("QuizId", "VocabularyId", "MaxQuestions")
                    VALUES (@quizId, @vocabId, 20);
                    """, connection, transaction);
                cmd.WithNullableInt("quizId", quizId).WithNullableInt("vocabId", vocabId);
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }

    private static async Task InsertQuizQuestionsInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int quizId,
        IReadOnlyList<CreateQuizQuestionInput>? questions,
        CancellationToken cancellationToken)
    {
        if (questions is not { Count: > 0 })
        {
            return;
        }

        foreach (var question in questions)
        {
            await using var cmd = new NpgsqlCommand("""
                INSERT INTO public."QuizQuestions" ("QuizId", "VocabularyId", "QuestionText", "OptionsJson", "CorrectAnswer")
                VALUES (@quizId, @vocabId, @questionText, @optionsJson, @correctAnswer);
                """, connection, transaction);
            cmd
                .WithNullableInt("quizId", quizId)
                .WithNullableInt("vocabId", question.VocabularyId)
                .WithNullableText("questionText", question.QuestionText.Trim())
                .WithNullableJsonb("optionsJson", JsonSerializer.Serialize(question.Options))
                .WithNullableText("correctAnswer", question.CorrectAnswer.Trim());
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

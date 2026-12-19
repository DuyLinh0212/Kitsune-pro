using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Common;

namespace Kitsune.Application.Modules.Assessment;

public interface IAssessmentReadRepository
{
    Task<IReadOnlyList<QuizModeDto>> GetAllQuizModesAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<QuizSummaryDto>> SearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<QuizDetailDto?> GetQuizDetailWithQuestionsAsync(
        int quizId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<QuizAttemptDto>> GetQuizAttemptHistoryAsync(
        int quizId,
        int? userIdFilter,
        int limit,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ExamSummaryDto>> SearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<ExamDetailDto?> GetExamDetailByIdAsync(
        long examId,
        bool includeAnswers,
        CancellationToken cancellationToken = default);

    Task<ExamAttemptDetailDto?> GetExamAttemptDetailAsync(
        long attemptId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ExamAttemptSummaryDto>> GetUserExamAttemptHistoryAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default);
}

public interface IAssessmentWriteRepository
{
    Task<QuizDetailDto> CreateQuizDefinitionAsync(
        int creatorUserId,
        CreateQuizCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SetQuizVisibilityAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteQuizSafelyAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<QuizAttemptDto?> SubmitQuizAttemptAndUpdateStatsAsync(
        int quizId,
        int userId,
        SubmitQuizAttemptCommand command,
        CancellationToken cancellationToken = default);

    Task<ExamDetailDto> CreateExamWithQuestionsAsync(
        int creatorUserId,
        CreateExamCommand command,
        CancellationToken cancellationToken = default);

    Task<ExamDetailDto?> UpdateExamMetadataAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        UpdateExamMetadataCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SetExamVisibilityAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<bool> RestoreExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<bool> PermanentlyDeleteExamAsync(
        long examId,
        CancellationToken cancellationToken = default);

    Task<ExamAttemptDetailDto?> GradeAndSaveExamAttemptAsync(
        long examId,
        int userId,
        SubmitExamAttemptCommand command,
        CancellationToken cancellationToken = default);
}

public sealed class AssessmentApplicationService(
    IAssessmentReadRepository readRepository,
    IAssessmentWriteRepository writeRepository)
{
    public Task<IReadOnlyList<QuizModeDto>> GetAllQuizModesAsync(CancellationToken cancellationToken = default) =>
        readRepository.GetAllQuizModesAsync(cancellationToken);

    public Task<PagedResult<QuizSummaryDto>> SearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchQuizzesByFilterAsync(query, cancellationToken);

    public async Task<Result<QuizDetailDto>> GetQuizDetailWithQuestionsAsync(
        int quizId,
        CancellationToken cancellationToken = default)
    {
        var detail = await readRepository.GetQuizDetailWithQuestionsAsync(quizId, cancellationToken);
        return detail is null
            ? Result.Failure<QuizDetailDto>(new Error("Assessment.NotFound", "Quiz was not found."))
            : Result.Success(detail);
    }

    public async Task<Result<QuizDetailDto>> CreateQuizDefinitionAsync(
        int creatorUserId,
        CreateQuizCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.QuizModeId <= 0)
        {
            return Result.Failure<QuizDetailDto>(
                new Error("Validation.Quiz", "Quiz title and valid quiz mode are required."));
        }

        var created = await writeRepository.CreateQuizDefinitionAsync(creatorUserId, command, cancellationToken);
        return Result.Success(created);
    }

    public async Task<Result> SetQuizVisibilityAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default) =>
        await writeRepository.SetQuizVisibilityAsync(quizId, requesterUserId, isAdmin, isPublic, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Quiz was not found or access was denied."));

    public async Task<Result> DeleteQuizSafelyAsync(
        int quizId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default) =>
        await writeRepository.DeleteQuizSafelyAsync(quizId, requesterUserId, isAdmin, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Quiz was not found or access was denied."));

    public async Task<Result<QuizAttemptDto>> SubmitQuizAttemptAsync(
        int quizId,
        int userId,
        SubmitQuizAttemptCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.TotalQuestionsCount <= 0 ||
            command.CorrectAnswersCount < 0 ||
            command.CorrectAnswersCount > command.TotalQuestionsCount)
        {
            return Result.Failure<QuizAttemptDto>(
                new Error("Validation.QuizAttempt", "Invalid quiz score bounds."));
        }

        var attempt = await writeRepository.SubmitQuizAttemptAndUpdateStatsAsync(quizId, userId, command, cancellationToken);
        return attempt is null
            ? Result.Failure<QuizAttemptDto>(new Error("Assessment.NotFound", "Quiz was not found."))
            : Result.Success(attempt);
    }

    public Task<IReadOnlyList<QuizAttemptDto>> GetQuizAttemptHistoryAsync(
        int quizId,
        int? userIdFilter,
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetQuizAttemptHistoryAsync(quizId, userIdFilter, Math.Clamp(limit, 1, 100), cancellationToken);

    public Task<PagedResult<ExamSummaryDto>> SearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchExamsByFilterAsync(query, cancellationToken);

    public async Task<Result<ExamDetailDto>> GetExamDetailByIdAsync(
        long examId,
        bool includeAnswers,
        CancellationToken cancellationToken = default)
    {
        var exam = await readRepository.GetExamDetailByIdAsync(examId, includeAnswers, cancellationToken);
        return exam is null
            ? Result.Failure<ExamDetailDto>(new Error("Assessment.NotFound", "Exam was not found."))
            : Result.Success(exam);
    }

    public async Task<Result<ExamDetailDto>> CreateExamWithQuestionsAsync(
        int creatorUserId,
        CreateExamCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.Questions.Count == 0)
        {
            return Result.Failure<ExamDetailDto>(
                new Error("Validation.Exam", "Exam title and at least one question are required."));
        }

        if (command.JlptLevel.HasValue && command.JlptLevel.Value is < 1 or > 5)
        {
            return Result.Failure<ExamDetailDto>(
                new Error("Validation.Exam", "JLPT level must be between 1 (N1) and 5 (N5)."));
        }

        var created = await writeRepository.CreateExamWithQuestionsAsync(creatorUserId, command, cancellationToken);
        return Result.Success(created);
    }

    public async Task<Result<ExamDetailDto>> UpdateExamMetadataAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        UpdateExamMetadataCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateExamMetadataAsync(examId, requesterUserId, isAdmin, command, cancellationToken);
        return updated is null
            ? Result.Failure<ExamDetailDto>(new Error("Assessment.NotFound", "Exam was not found or access was denied."))
            : Result.Success(updated);
    }

    public async Task<Result> SetExamVisibilityAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        bool isPublic,
        CancellationToken cancellationToken = default) =>
        await writeRepository.SetExamVisibilityAsync(examId, requesterUserId, isAdmin, isPublic, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Exam was not found or access was denied."));

    public async Task<Result> SoftDeleteExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default) =>
        await writeRepository.SoftDeleteExamAsync(examId, requesterUserId, isAdmin, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Exam was not found or access was denied."));

    public async Task<Result> RestoreExamAsync(
        long examId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default) =>
        await writeRepository.RestoreExamAsync(examId, requesterUserId, isAdmin, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Deleted exam was not found or access was denied."));

    public async Task<Result> PermanentlyDeleteExamAsync(
        long examId,
        CancellationToken cancellationToken = default) =>
        await writeRepository.PermanentlyDeleteExamAsync(examId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Assessment.NotFound", "Exam was not found."));

    public async Task<Result<ExamAttemptDetailDto>> SubmitExamAttemptAsync(
        long examId,
        int userId,
        SubmitExamAttemptCommand command,
        CancellationToken cancellationToken = default)
    {
        var graded = await writeRepository.GradeAndSaveExamAttemptAsync(examId, userId, command, cancellationToken);
        return graded is null
            ? Result.Failure<ExamAttemptDetailDto>(new Error("Assessment.NotFound", "Exam was not found or has no questions."))
            : Result.Success(graded);
    }

    public async Task<Result<ExamAttemptDetailDto>> GetExamAttemptDetailAsync(
        long attemptId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var detail = await readRepository.GetExamAttemptDetailAsync(attemptId, requesterUserId, isAdmin, cancellationToken);
        return detail is null
            ? Result.Failure<ExamAttemptDetailDto>(new Error("Assessment.NotFound", "Exam attempt was not found."))
            : Result.Success(detail);
    }

    public Task<IReadOnlyList<ExamAttemptSummaryDto>> GetUserExamAttemptHistoryAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetUserExamAttemptHistoryAsync(userId, Math.Clamp(limit, 1, 100), cancellationToken);
}

public sealed class SearchExamsByFilterHandler(IAssessmentReadRepository repository)
{
    public Task<PagedResult<ExamSummaryDto>> HandleSearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchExamsByFilterAsync(query, cancellationToken);
}

public sealed class SearchQuizzesByFilterHandler(IAssessmentReadRepository repository)
{
    public Task<PagedResult<QuizSummaryDto>> HandleSearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchQuizzesByFilterAsync(query, cancellationToken);
}

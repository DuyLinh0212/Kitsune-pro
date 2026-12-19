using Kitsune.Modules.Assessment.Domain;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;

namespace Kitsune.Modules.Assessment.Application;

public sealed record ExamSummaryDto(
    long Id,
    string Title,
    string? Description,
    int? JlptLevel,
    int? TimeLimitInSeconds,
    bool IsPublic,
    int QuestionCount,
    DateTimeOffset CreatedAt);

public sealed record QuizSummaryDto(
    int Id,
    string Title,
    string? Description,
    string ModeName,
    int TimeLimitInSeconds,
    bool IsPublic,
    DateTime CreatedAt);

public sealed record SearchExamsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    AssessmentVisibilityFilter Visibility,
    PagedRequest Pagination);

public sealed record SearchQuizzesByFilterQuery(
    string? Keyword,
    AssessmentVisibilityFilter Visibility,
    PagedRequest Pagination);

public interface IAssessmentReadRepository
{
    Task<PagedResult<ExamSummaryDto>> SearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<PagedResult<QuizSummaryDto>> SearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default);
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

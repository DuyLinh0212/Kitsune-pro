using Kitsune.Modules.Learning.Domain;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;

namespace Kitsune.Modules.Learning.Application;

public sealed record LearningTopicSummaryDto(
    long Id,
    string Title,
    string? Description,
    int? JlptLevel,
    bool IsPublished,
    int LessonCount,
    DateTimeOffset CreatedAt);

public sealed record SearchLearningTopicsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    TopicPublishFilter PublishFilter,
    PagedRequest Pagination);

public interface ILearningReadRepository
{
    Task<PagedResult<LearningTopicSummaryDto>> SearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default);
}

public sealed class SearchLearningTopicsByFilterHandler(ILearningReadRepository repository)
{
    public Task<PagedResult<LearningTopicSummaryDto>> HandleSearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchLearningTopicsByFilterAsync(query, cancellationToken);
}

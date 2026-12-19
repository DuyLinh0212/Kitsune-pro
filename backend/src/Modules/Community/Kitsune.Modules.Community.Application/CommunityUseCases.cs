using Kitsune.Modules.Community.Domain;
using Kitsune.Shared.Application.Pagination;

namespace Kitsune.Modules.Community.Application;

public sealed record CommunityPostSummaryDto(
    int Id,
    string Title,
    string Excerpt,
    string AuthorName,
    int LikesCount,
    int CommentsCount,
    DateTime CreatedAt);

public sealed record SearchCommunityPostsByFilterQuery(
    string? Keyword,
    PostSortOrder SortOrder,
    PagedRequest Pagination);

public interface ICommunityReadRepository
{
    Task<PagedResult<CommunityPostSummaryDto>> SearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default);
}

public sealed class SearchCommunityPostsByFilterHandler(ICommunityReadRepository repository)
{
    public Task<PagedResult<CommunityPostSummaryDto>> HandleSearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchCommunityPostsByFilterAsync(query, cancellationToken);
}

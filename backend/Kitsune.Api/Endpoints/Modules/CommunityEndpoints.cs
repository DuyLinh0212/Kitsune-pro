using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Community;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class CommunityEndpoints
{
    public static IEndpointRouteBuilder MapCommunityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/community").WithTags("Community");

        group.MapGet("/posts", SearchCommunityPostsByFilterAsync)
            .WithName("SearchCommunityPostsByFilter");

        return endpoints;
    }

    private static async Task<IResult> SearchCommunityPostsByFilterAsync(
        string? keyword,
        PostSortOrder? sortOrder,
        int? page,
        int? pageSize,
        SearchCommunityPostsByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchCommunityPostsByFilterQuery(
            keyword,
            sortOrder ?? PostSortOrder.Newest,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchCommunityPostsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }
}

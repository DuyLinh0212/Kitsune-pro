using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Learning;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class LearningEndpoints
{
    public static IEndpointRouteBuilder MapLearningEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/learning").WithTags("Learning");

        group.MapGet("/topics", SearchLearningTopicsByFilterAsync)
            .WithName("SearchLearningTopicsByFilter");

        return endpoints;
    }

    private static async Task<IResult> SearchLearningTopicsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        TopicPublishFilter? publishFilter,
        int? page,
        int? pageSize,
        SearchLearningTopicsByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchLearningTopicsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            publishFilter ?? TopicPublishFilter.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchLearningTopicsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }
}

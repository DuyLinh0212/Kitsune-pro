using Kitsune.Modules.Learning.Application;
using Kitsune.Modules.Learning.Domain;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Kitsune.Modules.Learning.Presentation;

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

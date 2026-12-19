using Kitsune.Modules.Assessment.Application;
using Kitsune.Modules.Assessment.Domain;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Kitsune.Modules.Assessment.Presentation;

public static class AssessmentEndpoints
{
    public static IEndpointRouteBuilder MapAssessmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/assessment").WithTags("Assessment");

        group.MapGet("/exams", SearchExamsByFilterAsync)
            .WithName("SearchExamsByFilter");

        group.MapGet("/quizzes", SearchQuizzesByFilterAsync)
            .WithName("SearchQuizzesByFilter");

        return endpoints;
    }

    private static async Task<IResult> SearchExamsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        AssessmentVisibilityFilter? visibility,
        int? page,
        int? pageSize,
        SearchExamsByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchExamsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            visibility ?? AssessmentVisibilityFilter.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchExamsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> SearchQuizzesByFilterAsync(
        string? keyword,
        AssessmentVisibilityFilter? visibility,
        int? page,
        int? pageSize,
        SearchQuizzesByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchQuizzesByFilterQuery(
            keyword,
            visibility ?? AssessmentVisibilityFilter.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchQuizzesByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }
}

using Kitsune.Shared.Application.Abstractions;

namespace Kitsune.Api.Endpoints;

public static class SystemEndpoints
{
    public static IEndpointRouteBuilder MapSystemEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/system").WithTags("System");

        group.MapGet("/health", GetSystemHealthAsync)
            .WithName("GetSystemHealth");

        group.MapGet("/overview", GetSystemOverviewMetricsAsync)
            .WithName("GetSystemOverviewMetrics");

        return endpoints;
    }

    private static async Task<IResult> GetSystemHealthAsync(
        ISystemHealthService healthService,
        CancellationToken cancellationToken)
    {
        var snapshot = await healthService.CheckDatabaseHealthAsync(cancellationToken);
        return TypedResults.Ok(snapshot);
    }

    private static async Task<IResult> GetSystemOverviewMetricsAsync(
        ISystemHealthService healthService,
        CancellationToken cancellationToken)
    {
        var metrics = await healthService.GetSystemOverviewMetricsAsync(cancellationToken);
        return TypedResults.Ok(metrics);
    }
}

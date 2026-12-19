using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.System;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints;

public static class SystemEndpoints
{
    public static IEndpointRouteBuilder MapSystemEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/system").WithTags("System");

        group.MapGet("/health", GetSystemHealthAsync)
            .WithName("GetSystemHealth")
            .AllowAnonymous();

        group.MapGet("/overview", GetSystemOverviewMetricsAsync)
            .WithName("GetSystemOverviewMetrics")
            .AllowAnonymous();

        group.MapGet("/search", SearchGlobalCatalogByKeywordAsync)
            .WithName("SearchGlobalCatalogByKeyword")
            .AllowAnonymous();

        group.MapGet("/dashboard-stats", GetAdminDashboardStatsAsync)
            .WithName("GetAdminDashboardStats")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapGet("/logs", SearchSystemLogsByFilterAsync)
            .WithName("SearchSystemLogsByFilter")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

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

    private static async Task<IResult> SearchGlobalCatalogByKeywordAsync(
        string? keyword,
        SystemAnalyticsService analyticsService,
        CancellationToken cancellationToken)
    {
        var result = await analyticsService.SearchGlobalCatalogByKeywordAsync(keyword, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> GetAdminDashboardStatsAsync(
        SystemAnalyticsService analyticsService,
        CancellationToken cancellationToken)
    {
        var stats = await analyticsService.GetAdminDashboardStatsAsync(cancellationToken);
        return TypedResults.Ok(stats);
    }

    private static async Task<IResult> SearchSystemLogsByFilterAsync(
        SystemLogType? logType,
        string? keyword,
        int? page,
        int? pageSize,
        SystemAnalyticsService analyticsService,
        CancellationToken cancellationToken)
    {
        var query = new SearchSystemLogsQuery(
            logType ?? SystemLogType.All,
            keyword,
            new PagedRequest(page ?? 1, pageSize ?? 20));

        var result = await analyticsService.SearchSystemLogsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }
}

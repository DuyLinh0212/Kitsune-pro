using Kitsune.Modules.Identity.Application.Abstractions;
using Kitsune.Modules.Identity.Domain.Entities;
using Kitsune.Shared.Application.Pagination;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Kitsune.Modules.Identity.Presentation;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity").WithTags("Identity");

        group.MapGet("/users", SearchUsersByFilterAsync)
            .WithName("SearchUsersByFilter");

        group.MapGet("/roles", GetAllRolesAsync)
            .WithName("GetAllRoles");

        return endpoints;
    }

    private static async Task<IResult> SearchUsersByFilterAsync(
        string? keyword,
        AccountStatusFilter? status,
        int? page,
        int? pageSize,
        SearchUsersByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchUsersByFilterQuery(
            keyword,
            status ?? AccountStatusFilter.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchUsersByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> GetAllRolesAsync(
        GetAllRolesHandler handler,
        CancellationToken cancellationToken)
    {
        var roles = await handler.HandleGetAllRolesAsync(cancellationToken);
        return TypedResults.Ok(roles);
    }
}

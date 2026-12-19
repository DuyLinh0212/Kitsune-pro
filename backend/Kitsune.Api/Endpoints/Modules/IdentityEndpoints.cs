using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Identity;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity")
            .WithTags("Identity")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapGet("/users", SearchUsersByFilterAsync)
            .WithName("SearchUsersByFilter");

        group.MapGet("/users/{userId:int}", GetUserByIdAsync)
            .WithName("GetUserById");

        group.MapPost("/users", CreateUserByAdminAsync)
            .WithName("CreateUserByAdmin");

        group.MapPatch("/users/{userId:int}", UpdateUserByAdminAsync)
            .WithName("UpdateUserByAdmin");

        group.MapPatch("/users/{userId:int}/verification", UpdateUserVerificationAsync)
            .WithName("UpdateUserVerification");

        group.MapPatch("/users/{userId:int}/status", UpdateUserActiveStatusAsync)
            .WithName("UpdateUserActiveStatus");

        group.MapPut("/users/{userId:int}/roles", ReplaceUserRolesAsync)
            .WithName("ReplaceUserRoles");

        group.MapDelete("/users/{userId:int}", DeleteUserByAdminAsync)
            .WithName("DeleteUserByAdmin");

        group.MapGet("/users/{userId:int}/activity-logs", GetUserActivityLogsAsync)
            .WithName("GetUserActivityLogs");

        group.MapGet("/roles", GetAllRolesAsync)
            .WithName("GetAllRoles");

        return endpoints;
    }

    private static async Task<IResult> SearchUsersByFilterAsync(
        string? keyword,
        AccountStatusFilter? status,
        string? roleName,
        int? page,
        int? pageSize,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var query = new SearchUsersByFilterQuery(
            keyword,
            status ?? AccountStatusFilter.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            roleName);

        var result = await adminService.SearchUsersByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> GetUserByIdAsync(
        int userId,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.GetUserByIdAsync(userId, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> CreateUserByAdminAsync(
        CreateUserByAdminCommand command,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.CreateUserByAdminAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/identity/users/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateUserByAdminAsync(
        int userId,
        UpdateUserByAdminCommand command,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.UpdateUserByAdminAsync(userId, command, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateUserVerificationAsync(
        int userId,
        UpdateUserFlagCommand command,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.SetUserVerificationAsync(userId, command.Value, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateUserActiveStatusAsync(
        int userId,
        UpdateUserFlagCommand command,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.SetUserActiveStatusAsync(userId, command.Value, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> ReplaceUserRolesAsync(
        int userId,
        ReplaceUserRolesCommand command,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.ReplaceUserRolesAsync(userId, command, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> DeleteUserByAdminAsync(
        int userId,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var result = await adminService.DeleteUserByAdminAsync(userId, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetUserActivityLogsAsync(
        int userId,
        int? limit,
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var logs = await adminService.GetUserActivityLogsAsync(userId, limit ?? 30, cancellationToken);
        return TypedResults.Ok(logs);
    }

    private static async Task<IResult> GetAllRolesAsync(
        IdentityAdminService adminService,
        CancellationToken cancellationToken)
    {
        var roles = await adminService.GetAllRolesAsync(cancellationToken);
        return TypedResults.Ok(roles);
    }
}

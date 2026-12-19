using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Identity;

namespace Kitsune.Api.Endpoints.Modules;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/login", LoginByIdentifierAsync)
            .WithName("LoginByIdentifier")
            .AllowAnonymous();

        group.MapPost("/register", RegisterUserAccountAsync)
            .WithName("RegisterUserAccount")
            .AllowAnonymous();

        group.MapPost("/forgot-password", RequestPasswordResetOtpAsync)
            .WithName("RequestPasswordResetOtp")
            .AllowAnonymous();

        group.MapPost("/reset-password", ResetPasswordWithOtpAsync)
            .WithName("ResetPasswordWithOtp")
            .AllowAnonymous();

        group.MapGet("/me", GetCurrentUserProfileAsync)
            .WithName("GetCurrentUserProfile")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/profile", UpdateCurrentUserProfileAsync)
            .WithName("UpdateCurrentUserProfile")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/profile/avatar", RemoveCurrentUserAvatarAsync)
            .WithName("RemoveCurrentUserAvatar")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/profile/stats", GetCurrentUserProfileStatsAsync)
            .WithName("GetCurrentUserProfileStats")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        return endpoints;
    }

    private static async Task<IResult> LoginByIdentifierAsync(
        LoginByIdentifierCommand command,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginByIdentifierAsync(command, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> RegisterUserAccountAsync(
        RegisterUserAccountCommand command,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RegisterUserAccountAsync(command, cancellationToken);
        return result.ToCreatedHttpResult("/api/auth/me");
    }

    private static async Task<IResult> RequestPasswordResetOtpAsync(
        RequestPasswordResetOtpCommand command,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RequestPasswordResetOtpAsync(command, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> ResetPasswordWithOtpAsync(
        ResetPasswordWithOtpCommand command,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.ResetPasswordWithOtpAsync(command, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetCurrentUserProfileAsync(
        ICurrentUserAccessor currentUser,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.GetCurrentUserProfileAsync(currentUser.RequireUserId(), cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateCurrentUserProfileAsync(
        UpdateCurrentUserProfileCommand command,
        ICurrentUserAccessor currentUser,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.UpdateCurrentUserProfileAsync(
            currentUser.RequireUserId(),
            command,
            cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> RemoveCurrentUserAvatarAsync(
        ICurrentUserAccessor currentUser,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.RemoveCurrentUserAvatarAsync(currentUser.RequireUserId(), cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetCurrentUserProfileStatsAsync(
        ICurrentUserAccessor currentUser,
        AuthApplicationService authService,
        CancellationToken cancellationToken)
    {
        var stats = await authService.GetCurrentUserProfileStatsAsync(currentUser.RequireUserId(), cancellationToken);
        return TypedResults.Ok(stats);
    }
}

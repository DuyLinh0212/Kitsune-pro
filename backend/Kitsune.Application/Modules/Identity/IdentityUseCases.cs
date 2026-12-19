using System.Security.Cryptography;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Common;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Identity;

public interface IIdentityReadRepository
{
    Task<PagedResult<UserSummaryDto>> SearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<UserProfileDto?> GetUserProfileByIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<UserCredentialsRecord?> FindUserCredentialsByIdentifierAsync(
        string normalizedIdentifier,
        CancellationToken cancellationToken = default);

    Task<UserProfileStatsDto> GetUserProfileStatsAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserActivityLogEntryDto>> GetUserActivityLogsAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleSummaryDto>> GetAllRolesAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsUserByEmailOrUsernameAsync(
        string email,
        string username,
        int? excludeUserId = null,
        CancellationToken cancellationToken = default);
}

public interface IIdentityWriteRepository
{
    Task<UserProfileDto> CreateUserAccountWithRolesAsync(
        string username,
        string email,
        string passwordHash,
        string? fullName,
        bool isVerified,
        bool isActive,
        IReadOnlyList<string> roleNames,
        CancellationToken cancellationToken = default);

    Task<UserProfileDto?> UpdateUserProfileAsync(
        int userId,
        UpdateCurrentUserProfileCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> ClearUserAvatarAsync(int userId, CancellationToken cancellationToken = default);

    Task<UserProfileDto?> UpdateUserByAdminAsync(
        int userId,
        UpdateUserByAdminCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SetUserVerificationAsync(
        int userId,
        bool isVerified,
        CancellationToken cancellationToken = default);

    Task<bool> SetUserActiveStatusAsync(
        int userId,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>?> ReplaceUserRolesAsync(
        int userId,
        IReadOnlyList<string> roleNames,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteUserAccountAsync(int userId, CancellationToken cancellationToken = default);

    Task SavePasswordResetOtpAsync(
        int userId,
        string otpCode,
        OtpPurpose purpose,
        DateTime expiredAtUtc,
        CancellationToken cancellationToken = default);

    Task<bool> ConsumeOtpAndUpdatePasswordAsync(
        int userId,
        string otpCode,
        OtpPurpose purpose,
        string newPasswordHash,
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}

public sealed class AuthApplicationService(
    IIdentityReadRepository readRepository,
    IIdentityWriteRepository writeRepository,
    IPasswordHashService passwordHashService,
    IJwtTokenGenerator jwtTokenGenerator)
{
    public async Task<Result<AuthTokenResponse>> LoginByIdentifierAsync(
        LoginByIdentifierCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Identifier) || string.IsNullOrWhiteSpace(command.Password))
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Auth.InvalidCredentials", "Email or username and password are required."));
        }

        var credentials = await readRepository.FindUserCredentialsByIdentifierAsync(
            command.Identifier.Trim(),
            cancellationToken);

        if (credentials is null)
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Auth.InvalidCredentials", "Invalid email/username or password."));
        }

        if (!credentials.IsActive)
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Auth.AccountDisabled", "This account has been deactivated."));
        }

        if (passwordHashService.IsLegacyPlaceholderHash(credentials.PasswordHash))
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Auth.PasswordResetRequired", "Please reset your password using OTP verification to activate sign-in."));
        }

        if (!passwordHashService.VerifyPassword(command.Password, credentials.PasswordHash))
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Auth.InvalidCredentials", "Invalid email/username or password."));
        }

        return Result.Success(BuildAuthTokenResponse(credentials));
    }

    public async Task<Result<AuthTokenResponse>> RegisterUserAccountAsync(
        RegisterUserAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        var username = command.Username.Trim();
        var email = command.Email.Trim().ToLowerInvariant();

        if (username.Length < 3 || username.Length > 50 || !email.Contains('@') || command.Password.Length < 6)
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Validation.Registration", "Provide a valid username (3-50 chars), email, and password (min 6 chars)."));
        }

        var exists = await readRepository.ExistsUserByEmailOrUsernameAsync(email, username, null, cancellationToken);
        if (exists)
        {
            return Result.Failure<AuthTokenResponse>(
                new Error("Identity.Duplicate", "An account with this email or username already exists."));
        }

        var passwordHash = passwordHashService.HashPassword(command.Password);
        var profile = await writeRepository.CreateUserAccountWithRolesAsync(
            username,
            email,
            passwordHash,
            command.FullName?.Trim(),
            isVerified: false,
            isActive: true,
            roleNames: ["USER"],
            cancellationToken);

        return Result.Success(BuildAuthTokenResponse(profile));
    }

    public async Task<Result<PasswordResetDispatchResult>> RequestPasswordResetOtpAsync(
        RequestPasswordResetOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return Result.Failure<PasswordResetDispatchResult>(
                new Error("Validation.Email", "A valid email address is required."));
        }

        var credentials = await readRepository.FindUserCredentialsByIdentifierAsync(email, cancellationToken);
        if (credentials is not null && credentials.IsActive)
        {
            var otpCode = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
            var expiredAtUtc = DateTime.UtcNow.AddMinutes(15);
            await writeRepository.SavePasswordResetOtpAsync(
                credentials.Id,
                otpCode,
                OtpPurpose.PasswordReset,
                expiredAtUtc,
                cancellationToken);
        }

        return Result.Success(new PasswordResetDispatchResult(
            "If an active account matches that email, a password reset code has been generated."));
    }

    public async Task<Result> ResetPasswordWithOtpAsync(
        ResetPasswordWithOtpCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Email) ||
            string.IsNullOrWhiteSpace(command.OtpCode) ||
            command.NewPassword.Length < 6)
        {
            return Result.Failure(
                new Error("Validation.PasswordReset", "Email, OTP code, and a password of at least 6 characters are required."));
        }

        var credentials = await readRepository.FindUserCredentialsByIdentifierAsync(
            command.Email.Trim().ToLowerInvariant(),
            cancellationToken);

        if (credentials is null)
        {
            return Result.Failure(new Error("Auth.InvalidOtp", "The verification code is invalid or expired."));
        }

        var newHash = passwordHashService.HashPassword(command.NewPassword);
        var consumed = await writeRepository.ConsumeOtpAndUpdatePasswordAsync(
            credentials.Id,
            command.OtpCode.Trim(),
            OtpPurpose.PasswordReset,
            newHash,
            DateTime.UtcNow,
            cancellationToken);

        return consumed
            ? Result.Success()
            : Result.Failure(new Error("Auth.InvalidOtp", "The verification code is invalid or expired."));
    }

    public async Task<Result<UserProfileDto>> GetCurrentUserProfileAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await readRepository.GetUserProfileByIdAsync(userId, cancellationToken);
        return profile is null
            ? Result.Failure<UserProfileDto>(new Error("Identity.NotFound", "User account was not found."))
            : Result.Success(profile);
    }

    public async Task<Result<UserProfileDto>> UpdateCurrentUserProfileAsync(
        int userId,
        UpdateCurrentUserProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(command.Username))
        {
            var trimmedUsername = command.Username.Trim();
            if (trimmedUsername.Length < 3 || trimmedUsername.Length > 50)
            {
                return Result.Failure<UserProfileDto>(
                    new Error("Validation.Username", "Username must be between 3 and 50 characters."));
            }

            var conflict = await readRepository.ExistsUserByEmailOrUsernameAsync(
                string.Empty,
                trimmedUsername,
                excludeUserId: userId,
                cancellationToken);
            if (conflict)
            {
                return Result.Failure<UserProfileDto>(
                    new Error("Identity.Duplicate", "That username is already in use."));
            }
        }

        var updated = await writeRepository.UpdateUserProfileAsync(userId, command, cancellationToken);
        return updated is null
            ? Result.Failure<UserProfileDto>(new Error("Identity.NotFound", "User account was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> RemoveCurrentUserAvatarAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var cleared = await writeRepository.ClearUserAvatarAsync(userId, cancellationToken);
        return cleared
            ? Result.Success()
            : Result.Failure(new Error("Identity.NotFound", "User account was not found."));
    }

    public Task<UserProfileStatsDto> GetCurrentUserProfileStatsAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetUserProfileStatsAsync(userId, cancellationToken);

    private AuthTokenResponse BuildAuthTokenResponse(UserCredentialsRecord credentials)
    {
        var profile = new UserProfileDto(
            credentials.Id,
            credentials.Username,
            credentials.Email,
            credentials.FullName,
            credentials.AvatarUrl,
            credentials.IsActive,
            credentials.IsVerified,
            credentials.CreatedAt,
            credentials.Roles);

        return BuildAuthTokenResponse(profile);
    }

    private AuthTokenResponse BuildAuthTokenResponse(UserProfileDto profile)
    {
        var token = jwtTokenGenerator.GenerateAccessToken(
            new JwtUserClaims(profile.Id, profile.Username, profile.Email, profile.Roles));

        return new AuthTokenResponse(token.AccessToken, token.ExpiresAtUtc, profile);
    }
}

public sealed class IdentityAdminService(
    IIdentityReadRepository readRepository,
    IIdentityWriteRepository writeRepository,
    IPasswordHashService passwordHashService)
{
    public Task<PagedResult<UserSummaryDto>> SearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchUsersByFilterAsync(query, cancellationToken);

    public async Task<Result<UserProfileDto>> GetUserByIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await readRepository.GetUserProfileByIdAsync(userId, cancellationToken);
        return profile is null
            ? Result.Failure<UserProfileDto>(new Error("Identity.NotFound", "User account was not found."))
            : Result.Success(profile);
    }

    public async Task<Result<UserProfileDto>> CreateUserByAdminAsync(
        CreateUserByAdminCommand command,
        CancellationToken cancellationToken = default)
    {
        var username = command.Username.Trim();
        var email = command.Email.Trim().ToLowerInvariant();
        if (username.Length < 3 || !email.Contains('@') || command.Password.Length < 6)
        {
            return Result.Failure<UserProfileDto>(
                new Error("Validation.User", "Valid username, email, and password (min 6 chars) are required."));
        }

        if (await readRepository.ExistsUserByEmailOrUsernameAsync(email, username, null, cancellationToken))
        {
            return Result.Failure<UserProfileDto>(
                new Error("Identity.Duplicate", "An account with this email or username already exists."));
        }

        var roleNames = command.RoleNames is { Count: > 0 } ? command.RoleNames : ["USER"];
        var passwordHash = passwordHashService.HashPassword(command.Password);

        var created = await writeRepository.CreateUserAccountWithRolesAsync(
            username,
            email,
            passwordHash,
            command.FullName?.Trim(),
            command.IsVerified,
            command.IsActive,
            roleNames,
            cancellationToken);

        return Result.Success(created);
    }

    public async Task<Result<UserProfileDto>> UpdateUserByAdminAsync(
        int userId,
        UpdateUserByAdminCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateUserByAdminAsync(userId, command, cancellationToken);
        return updated is null
            ? Result.Failure<UserProfileDto>(new Error("Identity.NotFound", "User account was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> SetUserVerificationAsync(
        int userId,
        bool isVerified,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.SetUserVerificationAsync(userId, isVerified, cancellationToken);
        return updated
            ? Result.Success()
            : Result.Failure(new Error("Identity.NotFound", "User account was not found."));
    }

    public async Task<Result> SetUserActiveStatusAsync(
        int userId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.SetUserActiveStatusAsync(userId, isActive, cancellationToken);
        return updated
            ? Result.Success()
            : Result.Failure(new Error("Identity.NotFound", "User account was not found."));
    }

    public async Task<Result<IReadOnlyList<string>>> ReplaceUserRolesAsync(
        int userId,
        ReplaceUserRolesCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.RoleNames.Count == 0)
        {
            return Result.Failure<IReadOnlyList<string>>(
                new Error("Validation.Roles", "At least one role must be assigned."));
        }

        var updatedRoles = await writeRepository.ReplaceUserRolesAsync(userId, command.RoleNames, cancellationToken);
        return updatedRoles is null
            ? Result.Failure<IReadOnlyList<string>>(new Error("Identity.NotFound", "User account was not found."))
            : Result.Success(updatedRoles);
    }

    public async Task<Result> DeleteUserByAdminAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var deleted = await writeRepository.DeleteUserAccountAsync(userId, cancellationToken);
        return deleted
            ? Result.Success()
            : Result.Failure(new Error("Identity.NotFound", "User account was not found."));
    }

    public Task<IReadOnlyList<UserActivityLogEntryDto>> GetUserActivityLogsAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetUserActivityLogsAsync(userId, Math.Clamp(limit, 1, 100), cancellationToken);

    public Task<IReadOnlyList<RoleSummaryDto>> GetAllRolesAsync(CancellationToken cancellationToken = default) =>
        readRepository.GetAllRolesAsync(cancellationToken);
}

public sealed class SearchUsersByFilterHandler(IIdentityReadRepository repository)
{
    public Task<PagedResult<UserSummaryDto>> HandleSearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchUsersByFilterAsync(query, cancellationToken);
}

public sealed class GetAllRolesHandler(IIdentityReadRepository repository)
{
    public Task<IReadOnlyList<RoleSummaryDto>> HandleGetAllRolesAsync(
        CancellationToken cancellationToken = default) =>
        repository.GetAllRolesAsync(cancellationToken);
}

using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Identity;

public sealed record UserSummaryDto(
    int Id,
    string Username,
    string Email,
    string? FullName,
    string? AvatarUrl,
    bool IsActive,
    bool IsVerified,
    DateTime CreatedAt,
    IReadOnlyList<string> Roles);

public sealed record UserProfileDto(
    int Id,
    string Username,
    string Email,
    string? FullName,
    string? AvatarUrl,
    bool IsActive,
    bool IsVerified,
    DateTime CreatedAt,
    IReadOnlyList<string> Roles);

public sealed record UserCredentialsRecord(
    int Id,
    string Username,
    string Email,
    string PasswordHash,
    string? FullName,
    string? AvatarUrl,
    bool IsActive,
    bool IsVerified,
    DateTime CreatedAt,
    IReadOnlyList<string> Roles);

public sealed record UserProfileStatsDto(
    int VocabularyCardCount,
    int KanjiCardCount,
    int QuizAttemptCount);

public sealed record UserActivityLogEntryDto(
    string EntryId,
    string SourceType,
    string Action,
    string Description,
    DateTime OccurredAt);

public sealed record RoleSummaryDto(int Id, string RoleName, string? Description);

public sealed record AuthTokenResponse(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc,
    UserProfileDto User);

public sealed record PasswordResetDispatchResult(string Message);

public sealed record LoginByIdentifierCommand(string Identifier, string Password);

public sealed record RegisterUserAccountCommand(
    string Username,
    string Email,
    string Password,
    string? FullName);

public sealed record RequestPasswordResetOtpCommand(string Email);

public sealed record ResetPasswordWithOtpCommand(
    string Email,
    string OtpCode,
    string NewPassword);

public sealed record UpdateCurrentUserProfileCommand(
    string? FullName,
    string? Username,
    string? AvatarUrl);

public sealed record SearchUsersByFilterQuery(
    string? Keyword,
    AccountStatusFilter Status,
    PagedRequest Pagination,
    string? RoleName = null);

public sealed record CreateUserByAdminCommand(
    string Username,
    string Email,
    string Password,
    string? FullName,
    bool IsVerified = false,
    bool IsActive = true,
    IReadOnlyList<string>? RoleNames = null);

public sealed record UpdateUserByAdminCommand(
    string? Username,
    string? Email,
    string? FullName,
    bool? IsVerified,
    bool? IsActive);

public sealed record ReplaceUserRolesCommand(IReadOnlyList<string> RoleNames);

public sealed record UpdateUserFlagCommand(bool Value);

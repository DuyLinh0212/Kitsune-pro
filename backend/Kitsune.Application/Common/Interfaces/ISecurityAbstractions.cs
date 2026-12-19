namespace Kitsune.Application.Common.Interfaces;

public sealed record JwtUserClaims(
    int UserId,
    string Username,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record GeneratedAccessToken(
    string AccessToken,
    DateTimeOffset ExpiresAtUtc);

public interface IPasswordHashService
{
    string HashPassword(string plainTextPassword);
    bool VerifyPassword(string plainTextPassword, string storedHash);
    bool IsLegacyPlaceholderHash(string? storedHash);
}

public interface IJwtTokenGenerator
{
    GeneratedAccessToken GenerateAccessToken(JwtUserClaims userClaims);
}

public interface ICurrentUserAccessor
{
    int? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    IReadOnlyList<string> Roles { get; }
    int RequireUserId();
}

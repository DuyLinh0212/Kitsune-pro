using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Kitsune.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Kitsune.Infrastructure.Security;

public sealed record JwtSecuritySettings(
    byte[] SigningKeyBytes,
    string Issuer,
    string Audience,
    int ExpiryMinutes)
{
    public SymmetricSecurityKey CreateSigningKey() => new(SigningKeyBytes);

    public static JwtSecuritySettings ResolveFromConfiguration(
        IConfiguration configuration,
        bool isDevelopment)
    {
        var rawSecret = Environment.GetEnvironmentVariable("JWT_SECRET")
            ?? configuration["Jwt:Key"]
            ?? string.Empty;

        byte[] keyBytes;
        if (string.IsNullOrWhiteSpace(rawSecret))
        {
            if (!isDevelopment)
            {
                throw new InvalidOperationException(
                    "JWT_SECRET must be configured with at least 32 characters in non-development environments.");
            }

            keyBytes = RandomNumberGenerator.GetBytes(32);
        }
        else
        {
            keyBytes = Encoding.UTF8.GetBytes(rawSecret.Trim());
            if (keyBytes.Length < 32)
            {
                keyBytes = SHA256.HashData(keyBytes);
            }
        }

        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")
            ?? configuration["Jwt:Issuer"]
            ?? "Kitsune.Api";
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")
            ?? configuration["Jwt:Audience"]
            ?? "Kitsune.Clients";
        var expiryRaw = Environment.GetEnvironmentVariable("JWT_EXPIRY_MINUTES")
            ?? configuration["Jwt:ExpiryMinutes"];
        var expiryMinutes = int.TryParse(expiryRaw, out var parsed) && parsed > 0
            ? parsed
            : 1440;

        return new JwtSecuritySettings(keyBytes, issuer, audience, expiryMinutes);
    }
}

public sealed class JwtTokenGenerator(JwtSecuritySettings settings) : IJwtTokenGenerator
{
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public GeneratedAccessToken GenerateAccessToken(JwtUserClaims userClaims)
    {
        var issuedAtUtc = DateTimeOffset.UtcNow;
        var expiresAtUtc = issuedAtUtc.AddMinutes(settings.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userClaims.UserId.ToString()),
            new(ClaimTypes.NameIdentifier, userClaims.UserId.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, userClaims.Username),
            new(JwtRegisteredClaimNames.Email, userClaims.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N"))
        };

        foreach (var role in userClaims.Roles)
        {
            if (!string.IsNullOrWhiteSpace(role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Trim().ToUpperInvariant()));
            }
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = issuedAtUtc.UtcDateTime,
            NotBefore = issuedAtUtc.UtcDateTime,
            Expires = expiresAtUtc.UtcDateTime,
            SigningCredentials = new SigningCredentials(
                settings.CreateSigningKey(),
                SecurityAlgorithms.HmacSha256)
        };

        var token = _tokenHandler.CreateToken(descriptor);
        return new GeneratedAccessToken(token, expiresAtUtc);
    }
}

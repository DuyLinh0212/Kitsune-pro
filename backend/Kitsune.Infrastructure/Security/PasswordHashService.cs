using System.Security.Cryptography;
using Kitsune.Application.Common.Interfaces;

namespace Kitsune.Infrastructure.Security;

public sealed class PasswordHashService : IPasswordHashService
{
    private const string HashPrefix = "PBKDF2-SHA256";
    private const string LegacyPlaceholder = "SUPABASE_AUTH";
    private const int SaltSizeBytes = 16;
    private const int KeySizeBytes = 32;
    private const int IterationCount = 100_000;

    public string HashPassword(string plainTextPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plainTextPassword);

        var salt = RandomNumberGenerator.GetBytes(SaltSizeBytes);
        var derivedKey = Rfc2898DeriveBytes.Pbkdf2(
            plainTextPassword,
            salt,
            IterationCount,
            HashAlgorithmName.SHA256,
            KeySizeBytes);

        return $"{HashPrefix}${IterationCount}${Convert.ToBase64String(salt)}${Convert.ToBase64String(derivedKey)}";
    }

    public bool VerifyPassword(string plainTextPassword, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(plainTextPassword) ||
            string.IsNullOrWhiteSpace(storedHash) ||
            IsLegacyPlaceholderHash(storedHash))
        {
            return false;
        }

        var segments = storedHash.Split('$');
        if (segments.Length != 4 ||
            !string.Equals(segments[0], HashPrefix, StringComparison.Ordinal) ||
            !int.TryParse(segments[1], out var iterations) ||
            iterations <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] expectedKey;
        try
        {
            salt = Convert.FromBase64String(segments[2]);
            expectedKey = Convert.FromBase64String(segments[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actualKey = Rfc2898DeriveBytes.Pbkdf2(
            plainTextPassword,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expectedKey.Length);

        return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
    }

    public bool IsLegacyPlaceholderHash(string? storedHash) =>
        string.Equals(storedHash?.Trim(), LegacyPlaceholder, StringComparison.OrdinalIgnoreCase);
}

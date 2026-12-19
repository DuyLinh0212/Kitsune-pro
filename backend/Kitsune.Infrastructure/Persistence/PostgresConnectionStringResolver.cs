using Kitsune.Domain.Enums;
using Npgsql;

namespace Kitsune.Infrastructure.Persistence;

public static class PostgresConnectionStringResolver
{
    public static (string ConnectionString, DatabaseTargetEnvironment Target) ResolveTargetConnectionString(
        string? rawTarget,
        string? localUrl,
        string? stagingUrl,
        string? productionUrl,
        string? fallbackConfigConnection)
    {
        var parsedTarget = ParseTargetEnvironment(rawTarget);
        var selected = parsedTarget switch
        {
            DatabaseTargetEnvironment.Local => FirstNonEmpty(localUrl, productionUrl, fallbackConfigConnection),
            DatabaseTargetEnvironment.Staging => FirstNonEmpty(stagingUrl, productionUrl, fallbackConfigConnection),
            _ => FirstNonEmpty(productionUrl, fallbackConfigConnection)
        };

        return (NormalizeConnectionString(selected), parsedTarget);
    }

    public static DatabaseTargetEnvironment ParseTargetEnvironment(string? rawTarget) =>
        (rawTarget ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "local" => DatabaseTargetEnvironment.Local,
            "staging" => DatabaseTargetEnvironment.Staging,
            _ => DatabaseTargetEnvironment.Production
        };

    private static string FirstNonEmpty(params string?[] candidates) =>
        candidates.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;

    public static string NormalizeConnectionString(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return string.Empty;
        }

        var trimmed = rawValue.Trim();
        if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        var uri = new Uri(trimmed);
        var isNeonPooler = uri.Host.Contains("-pooler.", StringComparison.OrdinalIgnoreCase);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Pooling = true,
            MaxPoolSize = 30,
            NoResetOnClose = isNeonPooler,
            MaxAutoPrepare = isNeonPooler ? 0 : 20
        };

        ApplyUserCredentials(builder, uri.UserInfo);
        ApplyQueryOptions(builder, uri.Query);

        return builder.ConnectionString;
    }

    private static void ApplyUserCredentials(NpgsqlConnectionStringBuilder builder, string userInfo)
    {
        if (string.IsNullOrEmpty(userInfo))
        {
            return;
        }

        var separatorIndex = userInfo.IndexOf(':');
        if (separatorIndex < 0)
        {
            builder.Username = Uri.UnescapeDataString(userInfo);
            return;
        }

        builder.Username = Uri.UnescapeDataString(userInfo[..separatorIndex]);
        builder.Password = Uri.UnescapeDataString(userInfo[(separatorIndex + 1)..]);
    }

    private static void ApplyQueryOptions(NpgsqlConnectionStringBuilder builder, string queryString)
    {
        if (string.IsNullOrWhiteSpace(queryString))
        {
            return;
        }

        var pairs = queryString.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
        foreach (var pair in pairs)
        {
            var parts = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0]).ToLowerInvariant();
            var value = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;

            if (key == "sslmode")
            {
                builder.SslMode = MapSslMode(value);
            }
            else if (key == "channel_binding")
            {
                builder.ChannelBinding = MapChannelBinding(value);
            }
        }
    }

    private static SslMode MapSslMode(string rawMode) => rawMode.ToLowerInvariant() switch
    {
        "disable" => SslMode.Disable,
        "allow" => SslMode.Allow,
        "prefer" => SslMode.Prefer,
        "require" => SslMode.Require,
        "verify-ca" => SslMode.VerifyCA,
        "verify-full" => SslMode.VerifyFull,
        _ => SslMode.Prefer
    };

    private static ChannelBinding MapChannelBinding(string rawMode) => rawMode.ToLowerInvariant() switch
    {
        "disable" => ChannelBinding.Disable,
        "require" => ChannelBinding.Require,
        _ => ChannelBinding.Prefer
    };
}

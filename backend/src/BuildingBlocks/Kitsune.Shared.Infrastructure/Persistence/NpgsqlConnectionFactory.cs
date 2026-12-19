using System.Data.Common;
using Kitsune.Shared.Application.Abstractions;
using Npgsql;

namespace Kitsune.Shared.Infrastructure.Persistence;

public sealed class NpgsqlConnectionFactory : IDatabaseConnectionFactory, IDisposable
{
    private readonly NpgsqlDataSource? _dataSource;

    public NpgsqlConnectionFactory(string normalizedConnectionString, string targetEnvironment)
    {
        TargetEnvironment = targetEnvironment;
        if (!string.IsNullOrWhiteSpace(normalizedConnectionString))
        {
            _dataSource = NpgsqlDataSource.Create(normalizedConnectionString);
        }
    }

    public bool IsConfigured => _dataSource is not null;
    public string TargetEnvironment { get; }

    public async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        if (_dataSource is null)
        {
            throw new InvalidOperationException("PostgreSQL connection string is not configured.");
        }

        return await _dataSource.OpenConnectionAsync(cancellationToken);
    }

    public void Dispose()
    {
        _dataSource?.Dispose();
    }
}

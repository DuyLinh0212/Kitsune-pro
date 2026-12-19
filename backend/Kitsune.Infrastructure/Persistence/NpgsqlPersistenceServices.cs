using System.Data.Common;
using System.Diagnostics;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Domain.Enums;
using Npgsql;

namespace Kitsune.Infrastructure.Persistence;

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

    public void Dispose() => _dataSource?.Dispose();
}

public sealed class PostgresSystemHealthService(IDatabaseConnectionFactory connectionFactory) : ISystemHealthService
{
    public async Task<DatabaseHealthSnapshot> CheckDatabaseHealthAsync(CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new DatabaseHealthSnapshot(DatabaseHealthState.Unconfigured, string.Empty, string.Empty, 0);
        }

        var stopwatch = Stopwatch.StartNew();
        try
        {
            await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT current_database(), current_setting('server_version');";

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var databaseName = string.Empty;
            var serverVersion = string.Empty;

            if (await reader.ReadAsync(cancellationToken))
            {
                databaseName = reader.GetString(0);
                serverVersion = reader.GetString(1);
            }

            stopwatch.Stop();
            return new DatabaseHealthSnapshot(
                DatabaseHealthState.Healthy,
                databaseName,
                serverVersion,
                stopwatch.ElapsedMilliseconds);
        }
        catch
        {
            stopwatch.Stop();
            return new DatabaseHealthSnapshot(
                DatabaseHealthState.Degraded,
                string.Empty,
                string.Empty,
                stopwatch.ElapsedMilliseconds);
        }
    }

    public async Task<SystemOverviewMetrics> GetSystemOverviewMetricsAsync(CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new SystemOverviewMetrics(0, 0, 0, 0, 0, 0, 0, 0, 0);
        }

        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM public."Vocabularies") AS total_vocabularies,
                (SELECT COUNT(*) FROM public."Kanji") AS total_kanji,
                (SELECT COUNT(*) FROM public."GrammarPoints" WHERE "IsDeleted" = false) AS total_grammar,
                (SELECT COUNT(*) FROM public."Topics" WHERE "IsPublished" = true) AS total_topics,
                (SELECT COUNT(*) FROM public."Lessons" WHERE "IsPublished" = true) AS total_lessons,
                (SELECT COUNT(*) FROM public."Exams" WHERE "IsDeleted" = false) AS total_exams,
                (SELECT COUNT(*) FROM public."Quizzes") AS total_quizzes,
                (SELECT COUNT(*) FROM public."Posts") AS total_posts,
                (SELECT COUNT(*) FROM public."Users") AS total_users;
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return new SystemOverviewMetrics(0, 0, 0, 0, 0, 0, 0, 0, 0);
        }

        return new SystemOverviewMetrics(
            reader.GetInt64(0),
            reader.GetInt64(1),
            reader.GetInt64(2),
            reader.GetInt64(3),
            reader.GetInt64(4),
            reader.GetInt64(5),
            reader.GetInt64(6),
            reader.GetInt64(7),
            reader.GetInt64(8));
    }
}

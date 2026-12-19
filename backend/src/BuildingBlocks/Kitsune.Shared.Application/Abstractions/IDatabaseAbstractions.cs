using System.Data.Common;
using Kitsune.Shared.Domain.Enums;

namespace Kitsune.Shared.Application.Abstractions;

public interface IDatabaseConnectionFactory
{
    bool IsConfigured { get; }
    string TargetEnvironment { get; }
    Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}

public sealed record DatabaseHealthSnapshot(
    DatabaseHealthState State,
    string DatabaseName,
    string ServerVersion,
    long LatencyMilliseconds);

public sealed record SystemOverviewMetrics(
    long TotalVocabularies,
    long TotalKanji,
    long TotalGrammarPoints,
    long TotalTopics,
    long TotalLessons,
    long TotalExams,
    long TotalQuizzes,
    long TotalPosts,
    long TotalUsers);

public interface ISystemHealthService
{
    Task<DatabaseHealthSnapshot> CheckDatabaseHealthAsync(CancellationToken cancellationToken = default);
    Task<SystemOverviewMetrics> GetSystemOverviewMetricsAsync(CancellationToken cancellationToken = default);
}

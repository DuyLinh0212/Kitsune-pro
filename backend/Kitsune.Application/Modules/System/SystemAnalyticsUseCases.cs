using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.System;

public sealed record LanguageBreakdownItemDto(
    int LanguageId,
    string LanguageCode,
    string LanguageName,
    long VocabularyCount);

public sealed record RecentRegisteredUserDto(
    int Id,
    string Username,
    string Email,
    string? FullName,
    string? AvatarUrl,
    DateTime CreatedAt);

public sealed record DailyGrowthPointDto(
    string DateIso,
    long NewUsersCount,
    long NewVocabulariesCount);

public sealed record AdminDashboardStatsDto(
    long TotalUsers,
    long TotalVocabularies,
    long TotalKanji,
    long TotalRadicals,
    long TotalFolders,
    long NewUsersToday,
    double SevenDayUserGrowthPercent,
    IReadOnlyList<LanguageBreakdownItemDto> VocabulariesByLanguage,
    IReadOnlyList<RecentRegisteredUserDto> RecentUsers,
    IReadOnlyList<DailyGrowthPointDto> DailyGrowthSeries);

public sealed record SystemLogEntryDto(
    string LogId,
    SystemLogType LogType,
    int? UserId,
    string? ActorName,
    string Action,
    string Summary,
    DateTime OccurredAt);

public sealed record SearchSystemLogsQuery(
    SystemLogType LogType,
    string? Keyword,
    PagedRequest Pagination);

public sealed record GlobalSearchResultItemDto(
    GlobalSearchEntityKind EntityKind,
    string EntityId,
    string Title,
    string Subtitle,
    string? Metadata);

public sealed record GlobalSearchResponseDto(
    string Keyword,
    IReadOnlyList<GlobalSearchResultItemDto> Posts,
    IReadOnlyList<GlobalSearchResultItemDto> Quizzes,
    IReadOnlyList<GlobalSearchResultItemDto> Vocabularies,
    IReadOnlyList<GlobalSearchResultItemDto> Kanji);

public interface ISystemAnalyticsRepository
{
    Task<AdminDashboardStatsDto> GetAdminDashboardStatsAsync(CancellationToken cancellationToken = default);

    Task<PagedResult<SystemLogEntryDto>> SearchSystemLogsByFilterAsync(
        SearchSystemLogsQuery query,
        CancellationToken cancellationToken = default);

    Task<GlobalSearchResponseDto> SearchGlobalCatalogByKeywordAsync(
        string keyword,
        CancellationToken cancellationToken = default);
}

public sealed class SystemAnalyticsService(ISystemAnalyticsRepository repository)
{
    public Task<AdminDashboardStatsDto> GetAdminDashboardStatsAsync(CancellationToken cancellationToken = default) =>
        repository.GetAdminDashboardStatsAsync(cancellationToken);

    public Task<PagedResult<SystemLogEntryDto>> SearchSystemLogsByFilterAsync(
        SearchSystemLogsQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchSystemLogsByFilterAsync(query, cancellationToken);

    public Task<GlobalSearchResponseDto> SearchGlobalCatalogByKeywordAsync(
        string? keyword,
        CancellationToken cancellationToken = default)
    {
        var normalized = keyword?.Trim() ?? string.Empty;
        if (normalized.Length < 1)
        {
            return Task.FromResult(new GlobalSearchResponseDto(string.Empty, [], [], [], []));
        }

        return repository.SearchGlobalCatalogByKeywordAsync(normalized, cancellationToken);
    }
}

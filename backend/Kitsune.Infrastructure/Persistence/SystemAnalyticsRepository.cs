using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.System;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Persistence;

public sealed class SystemAnalyticsRepository(IDatabaseConnectionFactory connectionFactory)
    : ISystemAnalyticsRepository
{
    public async Task<AdminDashboardStatsDto> GetAdminDashboardStatsAsync(
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new AdminDashboardStatsDto(0, 0, 0, 0, 0, 0, 0, [], [], []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        var (totalUsers, totalVocab, totalKanji, totalRadicals, totalFolders, newToday, current7Days, previous7Days) =
            await FetchHeadlineKpisAsync(connection, cancellationToken);

        var growthPercent = previous7Days == 0
            ? (current7Days > 0 ? 100d : 0d)
            : Math.Round((current7Days - previous7Days) * 100d / previous7Days, 2);

        var languageBreakdown = await FetchLanguageBreakdownAsync(connection, cancellationToken);
        var recentUsers = await FetchRecentUsersAsync(connection, cancellationToken);
        var dailyGrowth = await FetchDailyGrowthSeriesAsync(connection, cancellationToken);

        return new AdminDashboardStatsDto(
            totalUsers,
            totalVocab,
            totalKanji,
            totalRadicals,
            totalFolders,
            newToday,
            growthPercent,
            languageBreakdown,
            recentUsers,
            dailyGrowth);
    }

    private const string UnifiedSystemLogsCte = """
        WITH unified_logs AS (
            SELECT
                'quiz-' || qa."Id"::text AS log_id,
                'QUIZ' AS log_type,
                qa."UserId" AS user_id,
                COALESCE(NULLIF(u."FullName", ''), u."Username") AS actor_name,
                'QUIZ_ATTEMPT' AS action_name,
                COALESCE(q."Title", 'Quiz #' || qa."QuizId"::text) || ' - ' || qa."AccuracyPercentage"::text || '%' AS summary,
                qa."CreatedAt" AS occurred_at
            FROM public."QuizAttempts" qa
            LEFT JOIN public."Users" u ON u."Id" = qa."UserId"
            LEFT JOIN public."Quizzes" q ON q."Id" = qa."QuizId"

            UNION ALL

            SELECT
                'srs-' || rl."Id"::text AS log_id,
                'SRS' AS log_type,
                sc."UserId" AS user_id,
                COALESCE(NULLIF(u."FullName", ''), u."Username") AS actor_name,
                'SRS_REVIEW' AS action_name,
                'Box ' || rl."OldBoxLevel"::text || ' -> ' || rl."NewBoxLevel"::text || ' (Rating ' || rl."Rating"::text || ')' AS summary,
                rl."ReviewedAt" AS occurred_at
            FROM public."SRSReviewLogs" rl
            INNER JOIN public."SRSCards" sc ON sc."Id" = rl."CardId"
            LEFT JOIN public."Users" u ON u."Id" = sc."UserId"

            UNION ALL

            SELECT
                'act-' || al."Id"::text AS log_id,
                'ACTIVITY' AS log_type,
                al."UserId" AS user_id,
                COALESCE(NULLIF(u."FullName", ''), u."Username") AS actor_name,
                al."Action" AS action_name,
                COALESCE(al."Description", al."Action") AS summary,
                al."Timestamp" AS occurred_at
            FROM public."UserActivityLogs" al
            LEFT JOIN public."Users" u ON u."Id" = al."UserId"

            UNION ALL

            SELECT
                'exc-' || el."Id"::text AS log_id,
                'EXCEPTION' AS log_type,
                el."UserId" AS user_id,
                COALESCE(NULLIF(u."FullName", ''), u."Username") AS actor_name,
                el."ExceptionType" AS action_name,
                el."Message" AS summary,
                el."Timestamp" AS occurred_at
            FROM public."SystemExceptionLogs" el
            LEFT JOIN public."Users" u ON u."Id" = el."UserId"
        )
        """;

    public async Task<PagedResult<SystemLogEntryDto>> SearchSystemLogsByFilterAsync(
        SearchSystemLogsQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<SystemLogEntryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        var typeFilter = query.LogType == SystemLogType.All ? null : query.LogType.ToString().ToUpperInvariant();

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var totalCount = await CountUnifiedSystemLogsAsync(connection, typeFilter, keywordPattern, cancellationToken);
        if (totalCount == 0)
        {
            return new PagedResult<SystemLogEntryDto>([], 0, page, pageSize);
        }

        var items = await FetchUnifiedSystemLogsPageAsync(
            connection,
            typeFilter,
            keywordPattern,
            pageSize,
            query.Pagination.Offset,
            cancellationToken);

        return new PagedResult<SystemLogEntryDto>(items, totalCount, page, pageSize);
    }

    private static async Task<int> CountUnifiedSystemLogsAsync(
        NpgsqlConnection connection,
        string? typeFilter,
        string? keywordPattern,
        CancellationToken cancellationToken)
    {
        await using var countCmd = new NpgsqlCommand(
            UnifiedSystemLogsCte + """
            SELECT COUNT(*)
            FROM unified_logs
            WHERE (@logType IS NULL OR log_type = @logType)
              AND (@keyword IS NULL OR action_name ILIKE @keyword OR summary ILIKE @keyword OR COALESCE(actor_name, '') ILIKE @keyword);
            """, connection);
        countCmd.WithNullableText("logType", typeFilter).WithNullableText("keyword", keywordPattern);
        return Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<SystemLogEntryDto>> FetchUnifiedSystemLogsPageAsync(
        NpgsqlConnection connection,
        string? typeFilter,
        string? keywordPattern,
        int limit,
        int offset,
        CancellationToken cancellationToken)
    {
        var items = new List<SystemLogEntryDto>();
        await using var dataCmd = new NpgsqlCommand(
            UnifiedSystemLogsCte + """
            SELECT log_id, log_type, user_id, actor_name, action_name, summary, occurred_at
            FROM unified_logs
            WHERE (@logType IS NULL OR log_type = @logType)
              AND (@keyword IS NULL OR action_name ILIKE @keyword OR summary ILIKE @keyword OR COALESCE(actor_name, '') ILIKE @keyword)
            ORDER BY occurred_at DESC
            LIMIT @limit OFFSET @offset;
            """, connection);
        dataCmd
            .WithNullableText("logType", typeFilter)
            .WithNullableText("keyword", keywordPattern)
            .WithNullableInt("limit", limit)
            .WithNullableInt("offset", offset);

        await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new SystemLogEntryDto(
                reader.GetString(0),
                ParseSystemLogType(reader.GetString(1)),
                reader.GetNullableInt32(2),
                reader.GetNullableString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetDateTime(6)));
        }

        return items;
    }

    public async Task<GlobalSearchResponseDto> SearchGlobalCatalogByKeywordAsync(
        string keyword,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new GlobalSearchResponseDto(keyword, [], [], [], []);
        }

        var pattern = $"%{keyword}%";
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        var posts = await SearchGlobalPostsAsync(connection, pattern, cancellationToken);
        var quizzes = await SearchGlobalQuizzesAsync(connection, pattern, cancellationToken);
        var vocabularies = await SearchGlobalVocabulariesAsync(connection, pattern, cancellationToken);
        var kanji = await SearchGlobalKanjiAsync(connection, pattern, cancellationToken);

        return new GlobalSearchResponseDto(keyword, posts, quizzes, vocabularies, kanji);
    }

    private static async Task<(long, long, long, long, long, long, long, long)> FetchHeadlineKpisAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT
                (SELECT COUNT(*) FROM public."Users"),
                (SELECT COUNT(*) FROM public."Vocabularies"),
                (SELECT COUNT(*) FROM public."Kanji"),
                (SELECT COUNT(*) FROM public."Radical"),
                (SELECT COUNT(*) FROM public."VocabularyFolder"),
                (SELECT COUNT(*) FROM public."Users" WHERE "CreatedAt" >= CURRENT_DATE),
                (SELECT COUNT(*) FROM public."Users" WHERE "CreatedAt" >= NOW() - INTERVAL '7 days'),
                (SELECT COUNT(*) FROM public."Users" WHERE "CreatedAt" >= NOW() - INTERVAL '14 days' AND "CreatedAt" < NOW() - INTERVAL '7 days');
            """, connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return (0, 0, 0, 0, 0, 0, 0, 0);
        }

        return (
            reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3),
            reader.GetInt64(4), reader.GetInt64(5), reader.GetInt64(6), reader.GetInt64(7));
    }

    private static async Task<IReadOnlyList<LanguageBreakdownItemDto>> FetchLanguageBreakdownAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT l."Id", l."LanguageCode", l."LanguageName", COUNT(v."Id")
            FROM public."Languages" l
            LEFT JOIN public."Vocabularies" v ON v."LanguageId" = l."Id"
            GROUP BY l."Id", l."LanguageCode", l."LanguageName"
            ORDER BY COUNT(v."Id") DESC, l."Id" ASC;
            """, connection);

        var items = new List<LanguageBreakdownItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new LanguageBreakdownItemDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3)));
        }

        return items;
    }

    private static async Task<IReadOnlyList<RecentRegisteredUserDto>> FetchRecentUsersAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "Username", "Email", "FullName", "AvatarUrl", "CreatedAt"
            FROM public."Users"
            ORDER BY "CreatedAt" DESC
            LIMIT 10;
            """, connection);

        var items = new List<RecentRegisteredUserDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new RecentRegisteredUserDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetNullableString(4),
                reader.GetDateTime(5)));
        }

        return items;
    }

    private static async Task<IReadOnlyList<DailyGrowthPointDto>> FetchDailyGrowthSeriesAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            WITH days AS (
                SELECT generate_series(CURRENT_DATE - INTERVAL '6 days', CURRENT_DATE, INTERVAL '1 day')::date AS day_date
            )
            SELECT
                TO_CHAR(d.day_date, 'YYYY-MM-DD') AS date_iso,
                (SELECT COUNT(*) FROM public."Users" u WHERE u."CreatedAt"::date = d.day_date) AS new_users,
                (SELECT COUNT(*) FROM public."Vocabularies" v WHERE v."CreatedAt"::date = d.day_date) AS new_vocab
            FROM days d
            ORDER BY d.day_date ASC;
            """, connection);

        var series = new List<DailyGrowthPointDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            series.Add(new DailyGrowthPointDto(
                reader.GetString(0),
                reader.GetInt64(1),
                reader.GetInt64(2)));
        }

        return series;
    }

    private static async Task<IReadOnlyList<GlobalSearchResultItemDto>> SearchGlobalPostsAsync(
        NpgsqlConnection connection,
        string pattern,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "Title", LEFT("Content", 120)
            FROM public."Posts"
            WHERE "Title" ILIKE @pattern OR "Content" ILIKE @pattern
            ORDER BY "CreatedAt" DESC
            LIMIT 4;
            """, connection);
        command.WithNullableText("pattern", pattern);

        var list = new List<GlobalSearchResultItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new GlobalSearchResultItemDto(
                GlobalSearchEntityKind.Post,
                reader.GetInt32(0).ToString(),
                reader.GetString(1),
                reader.GetString(2),
                null));
        }

        return list;
    }

    private static async Task<IReadOnlyList<GlobalSearchResultItemDto>> SearchGlobalQuizzesAsync(
        NpgsqlConnection connection,
        string pattern,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT q."Id", q."Title", COALESCE(m."ModeName", 'Quiz'), q."TimeLimitInSeconds"
            FROM public."Quizzes" q
            LEFT JOIN public."QuizModes" m ON m."Id" = q."QuizModeId"
            WHERE q."IsPublic" = TRUE
              AND (q."Title" ILIKE @pattern OR COALESCE(q."Description", '') ILIKE @pattern)
            ORDER BY q."CreatedAt" DESC
            LIMIT 4;
            """, connection);
        command.WithNullableText("pattern", pattern);

        var list = new List<GlobalSearchResultItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new GlobalSearchResultItemDto(
                GlobalSearchEntityKind.Quiz,
                reader.GetInt32(0).ToString(),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3).ToString()));
        }

        return list;
    }

    private static async Task<IReadOnlyList<GlobalSearchResultItemDto>> SearchGlobalVocabulariesAsync(
        NpgsqlConnection connection,
        string pattern,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "Word", "Meaning", "Pronunciation"
            FROM public."Vocabularies"
            WHERE "Word" ILIKE @pattern OR COALESCE("Pronunciation", '') ILIKE @pattern OR "Meaning" ILIKE @pattern
            ORDER BY "Id" ASC
            LIMIT 5;
            """, connection);
        command.WithNullableText("pattern", pattern);

        var list = new List<GlobalSearchResultItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new GlobalSearchResultItemDto(
                GlobalSearchEntityKind.Vocabulary,
                reader.GetInt32(0).ToString(),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3)));
        }

        return list;
    }

    private static async Task<IReadOnlyList<GlobalSearchResultItemDto>> SearchGlobalKanjiAsync(
        NpgsqlConnection connection,
        string pattern,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "Character", "Meaning", "AmHanViet"
            FROM public."Kanji"
            WHERE "Character" ILIKE @pattern OR "AmHanViet" ILIKE @pattern OR "Meaning" ILIKE @pattern
            ORDER BY "JlptLevel" DESC NULLS LAST, "StrokeCount" ASC
            LIMIT 5;
            """, connection);
        command.WithNullableText("pattern", pattern);

        var list = new List<GlobalSearchResultItemDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            list.Add(new GlobalSearchResultItemDto(
                GlobalSearchEntityKind.Kanji,
                reader.GetInt32(0).ToString(),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3)));
        }

        return list;
    }

    private static SystemLogType ParseSystemLogType(string rawType) => rawType switch
    {
        "QUIZ" => SystemLogType.Quiz,
        "SRS" => SystemLogType.Srs,
        "EXCEPTION" => SystemLogType.Exception,
        _ => SystemLogType.Activity
    };
}

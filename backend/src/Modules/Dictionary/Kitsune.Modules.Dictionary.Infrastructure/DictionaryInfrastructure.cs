using Kitsune.Modules.Dictionary.Application;
using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Modules.Dictionary.Infrastructure;

public sealed class DictionaryReadRepository(IDatabaseConnectionFactory connectionFactory) : IDictionaryReadRepository
{
    public async Task<PagedResult<VocabularySummaryDto>> SearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return EmptyPage<VocabularySummaryDto>(query.Pagination);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = ToLikePattern(query.Keyword);
        var totalCount = await CountVocabulariesAsync(connection, keywordPattern, query.LanguageId, cancellationToken);
        var items = await FetchVocabularyPageAsync(connection, keywordPattern, query.LanguageId, query.Pagination, cancellationToken);

        return new PagedResult<VocabularySummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    public async Task<PagedResult<KanjiSummaryDto>> SearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return EmptyPage<KanjiSummaryDto>(query.Pagination);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = ToLikePattern(query.Keyword);
        int? levelFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;

        var totalCount = await CountKanjiAsync(connection, keywordPattern, levelFilter, cancellationToken);
        var items = await FetchKanjiPageAsync(connection, keywordPattern, levelFilter, query.Pagination, cancellationToken);

        return new PagedResult<KanjiSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    public async Task<PagedResult<GrammarPointSummaryDto>> SearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return EmptyPage<GrammarPointSummaryDto>(query.Pagination);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = ToLikePattern(query.Keyword);
        int? levelFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;

        var totalCount = await CountGrammarPointsAsync(connection, keywordPattern, levelFilter, cancellationToken);
        var items = await FetchGrammarPageAsync(connection, keywordPattern, levelFilter, query.Pagination, cancellationToken);

        return new PagedResult<GrammarPointSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    private static string? ToLikePattern(string? keyword) =>
        string.IsNullOrWhiteSpace(keyword) ? null : $"%{keyword.Trim()}%";

    private static PagedResult<T> EmptyPage<T>(PagedRequest pagination) =>
        new([], 0, pagination.NormalizedPage, pagination.NormalizedPageSize);

    private static async Task<int> CountVocabulariesAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? languageId,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Vocabularies" v
            WHERE (@keyword IS NULL OR v."Word" ILIKE @keyword OR COALESCE(v."Pronunciation", '') ILIKE @keyword OR v."Meaning" ILIKE @keyword)
              AND (@languageId IS NULL OR v."LanguageId" = @languageId);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("languageId", NpgsqlDbType.Integer) { Value = (object?)languageId ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<VocabularySummaryDto>> FetchVocabularyPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? languageId,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT v."Id", v."Word", v."Pronunciation", v."Meaning", f."FolderName", l."LanguageCode"
            FROM public."Vocabularies" v
            LEFT JOIN public."VocabularyFolder" f ON f."Id" = v."FolderId"
            LEFT JOIN public."Languages" l ON l."Id" = v."LanguageId"
            WHERE (@keyword IS NULL OR v."Word" ILIKE @keyword OR COALESCE(v."Pronunciation", '') ILIKE @keyword OR v."Meaning" ILIKE @keyword)
              AND (@languageId IS NULL OR v."LanguageId" = @languageId)
            ORDER BY v."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("languageId", NpgsqlDbType.Integer) { Value = (object?)languageId ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<VocabularySummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new VocabularySummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5)));
        }

        return items;
    }

    private static async Task<int> CountKanjiAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Kanji" k
            WHERE (@keyword IS NULL OR k."Character" ILIKE @keyword OR k."AmHanViet" ILIKE @keyword OR k."Meaning" ILIKE @keyword OR COALESCE(k."Onyomi", '') ILIKE @keyword OR COALESCE(k."Kunyomi", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR k."JlptLevel" = @jlptLevel);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<KanjiSummaryDto>> FetchKanjiPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT k."Id", k."Character", k."Onyomi", k."Kunyomi", k."AmHanViet", k."Meaning", k."StrokeCount", k."JlptLevel", r."RadicalCharacter"
            FROM public."Kanji" k
            LEFT JOIN public."Radical" r ON r."Id" = k."RadicalId"
            WHERE (@keyword IS NULL OR k."Character" ILIKE @keyword OR k."AmHanViet" ILIKE @keyword OR k."Meaning" ILIKE @keyword OR COALESCE(k."Onyomi", '') ILIKE @keyword OR COALESCE(k."Kunyomi", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR k."JlptLevel" = @jlptLevel)
            ORDER BY k."JlptLevel" DESC NULLS LAST, k."StrokeCount" ASC, k."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<KanjiSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new KanjiSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetInt32(6),
                reader.IsDBNull(7) ? null : reader.GetInt32(7),
                reader.IsDBNull(8) ? null : reader.GetString(8)));
        }

        return items;
    }

    private static async Task<int> CountGrammarPointsAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."GrammarPoints" g
            WHERE g."IsDeleted" = false
              AND (@keyword IS NULL OR g."Title" ILIKE @keyword OR g."Meaning" ILIKE @keyword OR COALESCE(g."Structure", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR g."JlptLevel" = @jlptLevel);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<GrammarPointSummaryDto>> FetchGrammarPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT g."Id", g."Title", g."Meaning", g."Structure", g."JlptLevel",
                   (SELECT COUNT(*)::int FROM public."GrammarExamples" e WHERE e."GrammarId" = g."Id") AS example_count
            FROM public."GrammarPoints" g
            WHERE g."IsDeleted" = false
              AND (@keyword IS NULL OR g."Title" ILIKE @keyword OR g."Meaning" ILIKE @keyword OR COALESCE(g."Structure", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR g."JlptLevel" = @jlptLevel)
            ORDER BY g."JlptLevel" DESC NULLS LAST, g."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<GrammarPointSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new GrammarPointSummaryDto(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetInt32(4),
                reader.GetInt32(5)));
        }

        return items;
    }
}

public static class DictionaryModuleDependencyInjection
{
    public static IServiceCollection AddDictionaryModule(this IServiceCollection services)
    {
        services.AddScoped<IDictionaryReadRepository, DictionaryReadRepository>();
        services.AddScoped<SearchVocabulariesByFilterHandler>();
        services.AddScoped<SearchKanjiByFilterHandler>();
        services.AddScoped<SearchGrammarPointsByFilterHandler>();
        return services;
    }
}

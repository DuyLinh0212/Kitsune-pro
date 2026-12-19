using Kitsune.Modules.Learning.Application;
using Kitsune.Modules.Learning.Domain;
using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Modules.Learning.Infrastructure;

public sealed class LearningReadRepository(IDatabaseConnectionFactory connectionFactory) : ILearningReadRepository
{
    public async Task<PagedResult<LearningTopicSummaryDto>> SearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<LearningTopicSummaryDto>([], 0, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? levelFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;
        bool? publishedFilter = query.PublishFilter switch
        {
            TopicPublishFilter.Published => true,
            TopicPublishFilter.Draft => false,
            _ => null
        };

        var totalCount = await CountTopicsAsync(connection, keywordPattern, levelFilter, publishedFilter, cancellationToken);
        var items = await FetchTopicPageAsync(connection, keywordPattern, levelFilter, publishedFilter, query.Pagination, cancellationToken);

        return new PagedResult<LearningTopicSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    private static async Task<int> CountTopicsAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        bool? publishedFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Topics" t
            WHERE (@keyword IS NULL OR t."Title" ILIKE @keyword OR COALESCE(t."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR t."JlptLevel" = @jlptLevel)
              AND (@isPublished IS NULL OR t."IsPublished" = @isPublished);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublished", NpgsqlDbType.Boolean) { Value = (object?)publishedFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<LearningTopicSummaryDto>> FetchTopicPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        bool? publishedFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT t."Id", t."Title", t."Description", t."JlptLevel", t."IsPublished",
                   (SELECT COUNT(*)::int FROM public."Lessons" l WHERE l."TopicId" = t."Id") AS lesson_count,
                   t."CreatedAt"
            FROM public."Topics" t
            WHERE (@keyword IS NULL OR t."Title" ILIKE @keyword OR COALESCE(t."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR t."JlptLevel" = @jlptLevel)
              AND (@isPublished IS NULL OR t."IsPublished" = @isPublished)
            ORDER BY t."JlptLevel" DESC NULLS LAST, t."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublished", NpgsqlDbType.Boolean) { Value = (object?)publishedFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<LearningTopicSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new LearningTopicSummaryDto(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetInt32(3),
                reader.GetBoolean(4),
                reader.GetInt32(5),
                reader.GetFieldValue<DateTimeOffset>(6)));
        }

        return items;
    }
}

public static class LearningModuleDependencyInjection
{
    public static IServiceCollection AddLearningModule(this IServiceCollection services)
    {
        services.AddScoped<ILearningReadRepository, LearningReadRepository>();
        services.AddScoped<SearchLearningTopicsByFilterHandler>();
        return services;
    }
}

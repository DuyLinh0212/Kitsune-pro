using Kitsune.Modules.Community.Application;
using Kitsune.Modules.Community.Domain;
using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Application.Pagination;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Modules.Community.Infrastructure;

public sealed class CommunityReadRepository(IDatabaseConnectionFactory connectionFactory) : ICommunityReadRepository
{
    public async Task<PagedResult<CommunityPostSummaryDto>> SearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<CommunityPostSummaryDto>([], 0, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";

        var totalCount = await CountPostsAsync(connection, keywordPattern, cancellationToken);
        var items = await FetchPostPageAsync(connection, keywordPattern, query.SortOrder, query.Pagination, cancellationToken);

        return new PagedResult<CommunityPostSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    private static async Task<int> CountPostsAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Posts" p
            WHERE (@keyword IS NULL OR p."Title" ILIKE @keyword OR p."Content" ILIKE @keyword);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<CommunityPostSummaryDto>> FetchPostPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        PostSortOrder sortOrder,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        var orderClause = sortOrder == PostSortOrder.MostLiked
            ? """p."LikesCount" DESC, p."CreatedAt" DESC"""
            : """p."CreatedAt" DESC""";

        await using var command = new NpgsqlCommand($"""
            SELECT p."Id", p."Title", LEFT(p."Content", 220) AS excerpt,
                   COALESCE(NULLIF(u."FullName", ''), u."Username") AS author_name,
                   p."LikesCount",
                   (SELECT COUNT(*)::int FROM public."PostComments" c WHERE c."PostId" = p."Id") AS comments_count,
                   p."CreatedAt"
            FROM public."Posts" p
            INNER JOIN public."Users" u ON u."Id" = p."UserId"
            WHERE (@keyword IS NULL OR p."Title" ILIKE @keyword OR p."Content" ILIKE @keyword)
            ORDER BY {orderClause}
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<CommunityPostSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new CommunityPostSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetInt32(5),
                reader.GetDateTime(6)));
        }

        return items;
    }
}

public static class CommunityModuleDependencyInjection
{
    public static IServiceCollection AddCommunityModule(this IServiceCollection services)
    {
        services.AddScoped<ICommunityReadRepository, CommunityReadRepository>();
        services.AddScoped<SearchCommunityPostsByFilterHandler>();
        return services;
    }
}

using Kitsune.Modules.Identity.Application.Abstractions;
using Kitsune.Modules.Identity.Domain.Entities;
using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Application.Pagination;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Modules.Identity.Infrastructure;

public sealed class IdentityReadRepository(IDatabaseConnectionFactory connectionFactory) : IIdentityReadRepository
{
    public async Task<PagedResult<UserSummaryDto>> SearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<UserSummaryDto>([], 0, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        bool? activeFilter = query.Status switch
        {
            AccountStatusFilter.Active => true,
            AccountStatusFilter.Inactive => false,
            _ => null
        };

        var totalCount = await CountUsersAsync(connection, keywordPattern, activeFilter, cancellationToken);
        var users = await FetchUserPageAsync(connection, keywordPattern, activeFilter, query.Pagination, cancellationToken);

        return new PagedResult<UserSummaryDto>(users, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    public async Task<IReadOnlyList<RoleSummaryDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """SELECT "Id", "RoleName", "Description" FROM public."Role" ORDER BY "Id";""",
            connection);

        var roles = new List<RoleSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            roles.Add(new RoleSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2)));
        }

        return roles;
    }

    private static async Task<int> CountUsersAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? activeFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Users" u
            WHERE (@keyword IS NULL OR u."Username" ILIKE @keyword OR u."Email" ILIKE @keyword OR COALESCE(u."FullName", '') ILIKE @keyword)
              AND (@isActive IS NULL OR u."IsActive" = @isActive);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isActive", NpgsqlDbType.Boolean) { Value = (object?)activeFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<UserSummaryDto>> FetchUserPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? activeFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT u."Id", u."Username", u."Email", u."FullName", u."AvatarUrl", u."IsActive", u."IsVerified", u."CreatedAt",
                   COALESCE(ARRAY_AGG(r."RoleName") FILTER (WHERE r."RoleName" IS NOT NULL), ARRAY[]::text[]) AS roles
            FROM public."Users" u
            LEFT JOIN public."User_Role" ur ON ur."UserId" = u."Id"
            LEFT JOIN public."Role" r ON r."Id" = ur."RoleId"
            WHERE (@keyword IS NULL OR u."Username" ILIKE @keyword OR u."Email" ILIKE @keyword OR COALESCE(u."FullName", '') ILIKE @keyword)
              AND (@isActive IS NULL OR u."IsActive" = @isActive)
            GROUP BY u."Id"
            ORDER BY u."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isActive", NpgsqlDbType.Boolean) { Value = (object?)activeFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<UserSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var roles = reader.IsDBNull(8) ? Array.Empty<string>() : reader.GetFieldValue<string[]>(8);
            items.Add(new UserSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.GetBoolean(5),
                reader.GetBoolean(6),
                reader.GetDateTime(7),
                roles));
        }

        return items;
    }
}

public static class IdentityModuleDependencyInjection
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services)
    {
        services.AddScoped<IIdentityReadRepository, IdentityReadRepository>();
        services.AddScoped<SearchUsersByFilterHandler>();
        services.AddScoped<GetAllRolesHandler>();
        return services;
    }
}

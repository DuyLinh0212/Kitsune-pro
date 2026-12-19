using System.Data.Common;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Identity;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Identity;

public sealed class IdentityReadRepository(IDatabaseConnectionFactory connectionFactory)
    : IIdentityReadRepository
{
    public async Task<PagedResult<UserSummaryDto>> SearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<UserSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        bool? isActiveFilter = query.Status switch
        {
            AccountStatusFilter.Active => true,
            AccountStatusFilter.Inactive => false,
            _ => null
        };
        var roleFilter = string.IsNullOrWhiteSpace(query.RoleName)
            ? null
            : query.RoleName.Trim().ToUpperInvariant();

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var totalCount = await CountUsersByFilterAsync(connection, keywordPattern, isActiveFilter, roleFilter, cancellationToken);
        if (totalCount == 0)
        {
            return new PagedResult<UserSummaryDto>([], 0, page, pageSize);
        }

        var users = await FetchUsersPageAsync(
            connection,
            keywordPattern,
            isActiveFilter,
            roleFilter,
            pageSize,
            query.Pagination.Offset,
            cancellationToken);

        return new PagedResult<UserSummaryDto>(users, totalCount, page, pageSize);
    }

    public async Task<UserProfileDto?> GetUserProfileByIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                u."Id", u."Username", u."Email", u."FullName", u."AvatarUrl",
                u."IsActive", u."IsVerified", u."CreatedAt",
                COALESCE(ARRAY_AGG(r."RoleName" ORDER BY r."RoleName") FILTER (WHERE r."RoleName" IS NOT NULL), ARRAY[]::text[])
            FROM public."Users" u
            LEFT JOIN public."User_Role" ur ON ur."UserId" = u."Id"
            LEFT JOIN public."Role" r ON r."Id" = ur."RoleId"
            WHERE u."Id" = @userId
            GROUP BY u."Id";
            """, connection);
        command.WithNullableInt("userId", userId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapUserProfile(reader) : null;
    }

    public async Task<UserCredentialsRecord?> FindUserCredentialsByIdentifierAsync(
        string normalizedIdentifier,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured || string.IsNullOrWhiteSpace(normalizedIdentifier))
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                u."Id", u."Username", u."Email", u."PasswordHash", u."FullName", u."AvatarUrl",
                u."IsActive", u."IsVerified", u."CreatedAt",
                COALESCE(ARRAY_AGG(r."RoleName" ORDER BY r."RoleName") FILTER (WHERE r."RoleName" IS NOT NULL), ARRAY[]::text[])
            FROM public."Users" u
            LEFT JOIN public."User_Role" ur ON ur."UserId" = u."Id"
            LEFT JOIN public."Role" r ON r."Id" = ur."RoleId"
            WHERE LOWER(u."Email") = LOWER(@identifier) OR LOWER(u."Username") = LOWER(@identifier)
            GROUP BY u."Id"
            LIMIT 1;
            """, connection);
        command.WithNullableText("identifier", normalizedIdentifier);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new UserCredentialsRecord(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetNullableString(4),
            reader.GetNullableString(5),
            reader.GetBoolean(6),
            reader.GetBoolean(7),
            reader.GetDateTime(8),
            reader.GetFieldValue<string[]>(9));
    }

    public async Task<UserProfileStatsDto> GetUserProfileStatsAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new UserProfileStatsDto(0, 0, 0);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                (SELECT COUNT(*)::int FROM public."SRSCards" WHERE "UserId" = @userId AND "VocabularyId" IS NOT NULL),
                (SELECT COUNT(*)::int FROM public."SRSCards" WHERE "UserId" = @userId AND "KanjiId" IS NOT NULL),
                (SELECT COUNT(*)::int FROM public."QuizAttempts" WHERE "UserId" = @userId);
            """, connection);
        command.WithNullableInt("userId", userId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new UserProfileStatsDto(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2))
            : new UserProfileStatsDto(0, 0, 0);
    }

    public async Task<IReadOnlyList<UserActivityLogEntryDto>> GetUserActivityLogsAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT entry_id, source_type, action_name, description, occurred_at
            FROM (
                SELECT
                    'act-' || l."Id"::text AS entry_id,
                    'ACTIVITY' AS source_type,
                    l."Action" AS action_name,
                    COALESCE(l."Description", l."Action") AS description,
                    l."Timestamp" AS occurred_at
                FROM public."UserActivityLogs" l
                WHERE l."UserId" = @userId

                UNION ALL

                SELECT
                    'quiz-' || qa."Id"::text AS entry_id,
                    'QUIZ' AS source_type,
                    'QUIZ_COMPLETED' AS action_name,
                    COALESCE(q."Title", 'Quiz #' || qa."QuizId"::text) || ' (' || qa."AccuracyPercentage"::text || '%)' AS description,
                    qa."CreatedAt" AS occurred_at
                FROM public."QuizAttempts" qa
                LEFT JOIN public."Quizzes" q ON q."Id" = qa."QuizId"
                WHERE qa."UserId" = @userId
            ) combined
            ORDER BY occurred_at DESC
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableInt("limit", limit);

        var items = new List<UserActivityLogEntryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new UserActivityLogEntryDto(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetDateTime(4)));
        }

        return items;
    }

    public async Task<IReadOnlyList<RoleSummaryDto>> GetAllRolesAsync(CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """SELECT "Id", "RoleName", "Description" FROM public."Role" ORDER BY "Id" ASC;""",
            connection);

        var roles = new List<RoleSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            roles.Add(new RoleSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetNullableString(2)));
        }

        return roles;
    }

    public async Task<bool> ExistsUserByEmailOrUsernameAsync(
        string email,
        string username,
        int? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return false;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT EXISTS(
                SELECT 1
                FROM public."Users" u
                WHERE (@excludeUserId IS NULL OR u."Id" <> @excludeUserId)
                  AND (
                      (@email <> '' AND LOWER(u."Email") = LOWER(@email))
                      OR (@username <> '' AND LOWER(u."Username") = LOWER(@username))
                  )
            );
            """, connection);
        command
            .WithNullableInt("excludeUserId", excludeUserId)
            .WithNullableText("email", email)
            .WithNullableText("username", username);

        return Convert.ToBoolean(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<int> CountUsersByFilterAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? isActiveFilter,
        string? roleFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(DISTINCT u."Id")
            FROM public."Users" u
            LEFT JOIN public."User_Role" ur ON ur."UserId" = u."Id"
            LEFT JOIN public."Role" r ON r."Id" = ur."RoleId"
            WHERE (@keyword IS NULL OR u."Username" ILIKE @keyword OR u."Email" ILIKE @keyword OR COALESCE(u."FullName", '') ILIKE @keyword)
              AND (@isActive IS NULL OR u."IsActive" = @isActive)
              AND (@roleName IS NULL OR UPPER(r."RoleName") = @roleName);
            """, connection);
        command
            .WithNullableText("keyword", keywordPattern)
            .WithNullableBool("isActive", isActiveFilter)
            .WithNullableText("roleName", roleFilter);

        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<UserSummaryDto>> FetchUsersPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? isActiveFilter,
        string? roleFilter,
        int limit,
        int offset,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT
                u."Id", u."Username", u."Email", u."FullName", u."AvatarUrl",
                u."IsActive", u."IsVerified", u."CreatedAt",
                COALESCE(ARRAY_AGG(r."RoleName" ORDER BY r."RoleName") FILTER (WHERE r."RoleName" IS NOT NULL), ARRAY[]::text[])
            FROM public."Users" u
            LEFT JOIN public."User_Role" ur ON ur."UserId" = u."Id"
            LEFT JOIN public."Role" r ON r."Id" = ur."RoleId"
            WHERE (@keyword IS NULL OR u."Username" ILIKE @keyword OR u."Email" ILIKE @keyword OR COALESCE(u."FullName", '') ILIKE @keyword)
              AND (@isActive IS NULL OR u."IsActive" = @isActive)
              AND (
                  @roleName IS NULL
                  OR EXISTS (
                      SELECT 1
                      FROM public."User_Role" ur2
                      INNER JOIN public."Role" r2 ON r2."Id" = ur2."RoleId"
                      WHERE ur2."UserId" = u."Id" AND UPPER(r2."RoleName") = @roleName
                  )
              )
            GROUP BY u."Id"
            ORDER BY u."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection);
        command
            .WithNullableText("keyword", keywordPattern)
            .WithNullableBool("isActive", isActiveFilter)
            .WithNullableText("roleName", roleFilter)
            .WithNullableInt("limit", limit)
            .WithNullableInt("offset", offset);

        var users = new List<UserSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(new UserSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetNullableString(4),
                reader.GetBoolean(5),
                reader.GetBoolean(6),
                reader.GetDateTime(7),
                reader.GetFieldValue<string[]>(8)));
        }

        return users;
    }

    private static UserProfileDto MapUserProfile(DbDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetString(2),
        reader.GetNullableString(3),
        reader.GetNullableString(4),
        reader.GetBoolean(5),
        reader.GetBoolean(6),
        reader.GetDateTime(7),
        reader.GetFieldValue<string[]>(8));
}

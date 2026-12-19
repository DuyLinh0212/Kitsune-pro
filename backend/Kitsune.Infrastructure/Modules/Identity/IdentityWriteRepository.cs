using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Identity;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Identity;

public sealed class IdentityWriteRepository(
    IDatabaseConnectionFactory connectionFactory,
    IIdentityReadRepository readRepository) : IIdentityWriteRepository
{
    public async Task<UserProfileDto> CreateUserAccountWithRolesAsync(
        string username,
        string email,
        string passwordHash,
        string? fullName,
        bool isVerified,
        bool isActive,
        IReadOnlyList<string> roleNames,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int newUserId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Users" ("Username", "PasswordHash", "Email", "FullName", "IsActive", "IsVerified")
            VALUES (@username, @passwordHash, @email, @fullName, @isActive, @isVerified)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableText("username", username)
                .WithNullableText("passwordHash", passwordHash)
                .WithNullableText("email", email)
                .WithNullableText("fullName", fullName)
                .WithNullableBool("isActive", isActive)
                .WithNullableBool("isVerified", isVerified);

            newUserId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        var normalizedRoles = roleNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim().ToUpperInvariant())
            .Distinct()
            .ToArray();

        if (normalizedRoles.Length == 0)
        {
            normalizedRoles = ["USER"];
        }

        await AssignRolesInTransactionAsync(connection, transaction, newUserId, normalizedRoles, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return (await readRepository.GetUserProfileByIdAsync(newUserId, cancellationToken))!;
    }

    public async Task<UserProfileDto?> UpdateUserProfileAsync(
        int userId,
        UpdateCurrentUserProfileCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var sqlCommand = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "FullName" = COALESCE(@fullName, "FullName"),
                "Username" = COALESCE(@username, "Username"),
                "AvatarUrl" = COALESCE(@avatarUrl, "AvatarUrl"),
                "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection);
        sqlCommand
            .WithNullableInt("userId", userId)
            .WithNullableText("fullName", command.FullName?.Trim())
            .WithNullableText("username", command.Username?.Trim())
            .WithNullableText("avatarUrl", command.AvatarUrl?.Trim());

        var rowsAffected = await sqlCommand.ExecuteNonQueryAsync(cancellationToken);
        if (rowsAffected == 0)
        {
            return null;
        }

        return await readRepository.GetUserProfileByIdAsync(userId, cancellationToken);
    }

    public async Task<bool> ClearUserAvatarAsync(int userId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "AvatarUrl" = NULL, "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection);
        command.WithNullableInt("userId", userId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<UserProfileDto?> UpdateUserByAdminAsync(
        int userId,
        UpdateUserByAdminCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var sqlCommand = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "Username" = COALESCE(@username, "Username"),
                "Email" = COALESCE(@email, "Email"),
                "FullName" = COALESCE(@fullName, "FullName"),
                "IsVerified" = COALESCE(@isVerified, "IsVerified"),
                "IsActive" = COALESCE(@isActive, "IsActive"),
                "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection);
        sqlCommand
            .WithNullableInt("userId", userId)
            .WithNullableText("username", command.Username?.Trim())
            .WithNullableText("email", command.Email?.Trim().ToLowerInvariant())
            .WithNullableText("fullName", command.FullName?.Trim())
            .WithNullableBool("isVerified", command.IsVerified)
            .WithNullableBool("isActive", command.IsActive);

        var rows = await sqlCommand.ExecuteNonQueryAsync(cancellationToken);
        return rows == 0 ? null : await readRepository.GetUserProfileByIdAsync(userId, cancellationToken);
    }

    public async Task<bool> SetUserVerificationAsync(
        int userId,
        bool isVerified,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "IsVerified" = @isVerified, "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableBool("isVerified", isVerified);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> SetUserActiveStatusAsync(
        int userId,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "IsActive" = @isActive, "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableBool("isActive", isActive);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<IReadOnlyList<string>?> ReplaceUserRolesAsync(
        int userId,
        IReadOnlyList<string> roleNames,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var existsCmd = new NpgsqlCommand(
            """SELECT EXISTS(SELECT 1 FROM public."Users" WHERE "Id" = @userId);""",
            connection,
            transaction))
        {
            existsCmd.WithNullableInt("userId", userId);
            if (!Convert.ToBoolean(await existsCmd.ExecuteScalarAsync(cancellationToken)))
            {
                return null;
            }
        }

        await using (var deleteCmd = new NpgsqlCommand(
            """DELETE FROM public."User_Role" WHERE "UserId" = @userId;""",
            connection,
            transaction))
        {
            deleteCmd.WithNullableInt("userId", userId);
            await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        var normalized = roleNames
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim().ToUpperInvariant())
            .Distinct()
            .ToArray();

        await AssignRolesInTransactionAsync(connection, transaction, userId, normalized, cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var refreshed = await readRepository.GetUserProfileByIdAsync(userId, cancellationToken);
        return refreshed?.Roles ?? [];
    }

    public async Task<bool> DeleteUserAccountAsync(int userId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var cleanupCmd = new NpgsqlCommand("""
            DELETE FROM public."SRSCards" WHERE "UserId" = @userId;
            DELETE FROM public."VocabularyBookmarks" WHERE "UserId" = @userId;
            DELETE FROM public."KanjiBookmarks" WHERE "UserId" = @userId;
            DELETE FROM public."Comments" WHERE "UserId" = @userId;
            DELETE FROM public."QuizAttempts" WHERE "UserId" = @userId;
            UPDATE public."Posts" SET "QuizId" = NULL
            WHERE "QuizId" IN (SELECT "Id" FROM public."Quizzes" WHERE "CreatorId" = @userId);
            DELETE FROM public."Quizzes" WHERE "CreatorId" = @userId;
            """, connection, transaction))
        {
            cleanupCmd.WithNullableInt("userId", userId);
            await cleanupCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        int deleted;
        await using (var command = new NpgsqlCommand(
            """DELETE FROM public."Users" WHERE "Id" = @userId;""",
            connection,
            transaction))
        {
            command.WithNullableInt("userId", userId);
            deleted = await command.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    public async Task SavePasswordResetOtpAsync(
        int userId,
        string otpCode,
        OtpPurpose purpose,
        DateTime expiredAtUtc,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            INSERT INTO public."OtpCodes" ("UserId", "Code", "Purpose", "ExpiredAt", "IsUsed")
            VALUES (@userId, @code, @purpose, @expiredAt, FALSE);
            """, connection);
        command
            .WithNullableInt("userId", userId)
            .WithNullableText("code", otpCode)
            .WithNullableText("purpose", EnumDatabaseMapper.ToDatabaseValue(purpose))
            .WithTimestampUtc("expiredAt", expiredAtUtc);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<bool> ConsumeOtpAndUpdatePasswordAsync(
        int userId,
        string otpCode,
        OtpPurpose purpose,
        string newPasswordHash,
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int? otpId;
        await using (var selectCmd = new NpgsqlCommand("""
            SELECT "Id"
            FROM public."OtpCodes"
            WHERE "UserId" = @userId
              AND "Code" = @code
              AND "Purpose" = @purpose
              AND "IsUsed" = FALSE
              AND "ExpiredAt" >= @utcNow
            ORDER BY "Id" DESC
            LIMIT 1
            FOR UPDATE;
            """, connection, transaction))
        {
            selectCmd
                .WithNullableInt("userId", userId)
                .WithNullableText("code", otpCode)
                .WithNullableText("purpose", EnumDatabaseMapper.ToDatabaseValue(purpose))
                .WithTimestampUtc("utcNow", utcNow);

            var scalar = await selectCmd.ExecuteScalarAsync(cancellationToken);
            otpId = scalar is null or DBNull ? null : Convert.ToInt32(scalar);
        }

        if (otpId is null)
        {
            return false;
        }

        await using (var markUsedCmd = new NpgsqlCommand(
            """UPDATE public."OtpCodes" SET "IsUsed" = TRUE WHERE "Id" = @otpId;""",
            connection,
            transaction))
        {
            markUsedCmd.WithNullableInt("otpId", otpId.Value);
            await markUsedCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var updatePassCmd = new NpgsqlCommand("""
            UPDATE public."Users"
            SET "PasswordHash" = @passwordHash, "UpdatedAt" = NOW()
            WHERE "Id" = @userId;
            """, connection, transaction))
        {
            updatePassCmd
                .WithNullableText("passwordHash", newPasswordHash)
                .WithNullableInt("userId", userId);
            await updatePassCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private static async Task AssignRolesInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int userId,
        string[] roleNames,
        CancellationToken cancellationToken)
    {
        if (roleNames.Length == 0)
        {
            return;
        }

        await using var roleCmd = new NpgsqlCommand("""
            INSERT INTO public."User_Role" ("UserId", "RoleId")
            SELECT @userId, r."Id"
            FROM public."Role" r
            WHERE UPPER(r."RoleName") = ANY(@roleNames)
            ON CONFLICT DO NOTHING;
            """, connection, transaction);
        roleCmd
            .WithNullableInt("userId", userId)
            .WithTextArray("roleNames", roleNames);

        await roleCmd.ExecuteNonQueryAsync(cancellationToken);
    }
}

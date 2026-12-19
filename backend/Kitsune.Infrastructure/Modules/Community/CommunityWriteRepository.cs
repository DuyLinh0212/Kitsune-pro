using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Community;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Community;

public sealed class CommunityWriteRepository(
    IDatabaseConnectionFactory connectionFactory,
    ICommunityReadRepository readRepository) : ICommunityWriteRepository
{
    public async Task<CommunityPostDetailDto> CreateCommunityPostAsync(
        int authorUserId,
        CreateCommunityPostCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Posts" ("UserId", "Title", "Content", "QuizId", "ImageUrl")
            VALUES (@userId, @title, @content, @quizId, @imageUrl)
            RETURNING "Id";
            """, connection);
        insertCmd
            .WithNullableInt("userId", authorUserId)
            .WithNullableText("title", command.Title.Trim())
            .WithNullableText("content", command.Content.Trim())
            .WithNullableInt("quizId", command.QuizId)
            .WithNullableText("imageUrl", command.ImageUrl?.Trim());

        var newPostId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync(cancellationToken));
        return (await readRepository.GetCommunityPostByIdAsync(newPostId, cancellationToken))!;
    }

    public async Task<int?> IncrementCommunityPostLikesAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Posts"
            SET "LikesCount" = "LikesCount" + 1
            WHERE "Id" = @postId
            RETURNING "LikesCount";
            """, connection);
        command.WithNullableInt("postId", postId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : Convert.ToInt32(result);
    }

    public async Task<bool> DeleteCommunityPostAsync(
        int postId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            DELETE FROM public."Posts"
            WHERE "Id" = @postId AND (@isAdmin = TRUE OR "UserId" = @userId);
            """, connection);
        command
            .WithNullableInt("postId", postId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableInt("userId", requesterUserId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<PostCommentNodeDto?> CreatePostCommentAndNotifyAsync(
        int postId,
        int authorUserId,
        CreatePostCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var postAuthor = await ResolvePostOwnerAsync(connection, transaction, postId, cancellationToken);
        if (postAuthor is null)
        {
            return null;
        }

        long newCommentId;
        DateTimeOffset createdAt;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."PostComments" ("PostId", "UserId", "Content", "ParentCommentId", "ImageUrl")
            VALUES (@postId, @userId, @content, @parentCommentId, @imageUrl)
            RETURNING "Id", "CreatedAt";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableBigInt("postId", postId)
                .WithNullableBigInt("userId", authorUserId)
                .WithNullableText("content", command.Content.Trim())
                .WithNullableBigInt("parentCommentId", command.ParentCommentId)
                .WithNullableText("imageUrl", command.ImageUrl?.Trim());

            await using var reader = await insertCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            newCommentId = reader.GetInt64(0);
            createdAt = reader.GetFieldValue<DateTimeOffset>(1);
        }

        var (authorName, authorAvatarUrl) = await ResolveUserDisplayAsync(connection, transaction, authorUserId, cancellationToken);
        await DispatchCommentNotificationsAsync(
            connection,
            transaction,
            postId,
            postAuthor.Value.OwnerId,
            postAuthor.Value.Title,
            newCommentId,
            command.ParentCommentId,
            authorUserId,
            authorName,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new PostCommentNodeDto(
            newCommentId,
            postId,
            authorUserId,
            authorName,
            authorAvatarUrl,
            command.Content.Trim(),
            command.ParentCommentId,
            0,
            command.ImageUrl?.Trim(),
            createdAt,
            []);
    }

    public async Task<int?> IncrementPostCommentLikesAsync(
        long commentId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."PostComments"
            SET "LikesCount" = "LikesCount" + 1
            WHERE "Id" = @commentId
            RETURNING "LikesCount";
            """, connection);
        command.WithNullableBigInt("commentId", commentId);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : Convert.ToInt32(result);
    }

    public async Task<bool> DeletePostCommentAsync(
        long commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            DELETE FROM public."PostComments"
            WHERE "Id" = @commentId AND (@isAdmin = TRUE OR "UserId" = @userId);
            """, connection);
        command
            .WithNullableBigInt("commentId", commentId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableBigInt("userId", requesterUserId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<ItemCommentDto?> CreateItemCommentAsync(
        int authorUserId,
        CreateItemCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var anchorPostId = command.PostId ?? await ResolveFallbackAnchorPostIdAsync(connection, cancellationToken);
        if (anchorPostId is null)
        {
            return null;
        }

        int newId;
        DateTime createdAt;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Comments" ("PostId", "UserId", "VocabularyId", "KanjiId", "Content")
            VALUES (@postId, @userId, @vocabularyId, @kanjiId, @content)
            RETURNING "Id", "CreatedAt";
            """, connection))
        {
            insertCmd
                .WithNullableInt("postId", anchorPostId.Value)
                .WithNullableInt("userId", authorUserId)
                .WithNullableBigInt("vocabularyId", command.VocabularyId)
                .WithNullableBigInt("kanjiId", command.KanjiId)
                .WithNullableText("content", command.Content.Trim());

            await using var reader = await insertCmd.ExecuteReaderAsync(cancellationToken);
            await reader.ReadAsync(cancellationToken);
            newId = reader.GetInt32(0);
            createdAt = reader.GetDateTime(1);
        }

        var (authorName, authorAvatar) = await ResolveUserDisplayAsync(connection, null, authorUserId, cancellationToken);
        return new ItemCommentDto(
            newId,
            authorUserId,
            anchorPostId.Value,
            command.VocabularyId,
            command.KanjiId,
            command.Content.Trim(),
            authorName,
            authorAvatar,
            IsOwn: true,
            createdAt);
    }

    public async Task<bool> DeleteItemCommentAsync(
        int commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            DELETE FROM public."Comments"
            WHERE "Id" = @commentId AND (@isAdmin = TRUE OR "UserId" = @userId);
            """, connection);
        command
            .WithNullableInt("commentId", commentId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableInt("userId", requesterUserId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> MarkNotificationAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Notification"
            SET "IsRead" = TRUE
            WHERE "Id" = @notificationId AND "UserId" = @userId;
            """, connection);
        command.WithNullableInt("notificationId", notificationId).WithNullableInt("userId", userId);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<int> MarkAllNotificationsAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            UPDATE public."Notification"
            SET "IsRead" = TRUE
            WHERE "UserId" = @userId AND "IsRead" = FALSE;
            """, connection);
        command.WithNullableInt("userId", userId);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<NotificationDto> CreateNotificationAsync(
        CreateNotificationCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Notification"
                ("UserId", "Type", "Title", "Message", "IsRead", "RelatedPostId", "RelatedCommentId", "RelatedUserId")
            VALUES (@userId, @type, @title, @message, FALSE, @relatedPostId, @relatedCommentId, @relatedUserId)
            RETURNING "Id", "CreatedAt";
            """, connection);
        insertCmd
            .WithNullableInt("userId", command.TargetUserId)
            .WithNullableText("type", EnumDatabaseMapper.ToDatabaseValue(command.Type))
            .WithNullableText("title", command.Title.Trim())
            .WithNullableText("message", command.Message.Trim())
            .WithNullableText("relatedPostId", command.RelatedPostId)
            .WithNullableInt("relatedCommentId", command.RelatedCommentId)
            .WithNullableInt("relatedUserId", command.RelatedUserId);

        await using var reader = await insertCmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);

        return new NotificationDto(
            reader.GetInt32(0),
            command.TargetUserId,
            command.Type,
            command.Title.Trim(),
            command.Message.Trim(),
            false,
            command.RelatedPostId,
            command.RelatedCommentId,
            command.RelatedUserId,
            reader.GetFieldValue<DateTimeOffset>(1));
    }

    private static async Task<(int OwnerId, string Title)?> ResolvePostOwnerAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int postId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand(
            """SELECT "UserId", "Title" FROM public."Posts" WHERE "Id" = @postId;""",
            connection,
            transaction);
        cmd.WithNullableInt("postId", postId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? (reader.GetInt32(0), reader.GetString(1))
            : null;
    }

    private static async Task<(string Name, string? AvatarUrl)> ResolveUserDisplayAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        int userId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand(
            """SELECT COALESCE(NULLIF("FullName", ''), "Username", 'User'), "AvatarUrl" FROM public."Users" WHERE "Id" = @userId;""",
            connection,
            transaction);
        cmd.WithNullableInt("userId", userId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? (reader.GetString(0), reader.GetNullableString(1))
            : ("User", null);
    }

    private static async Task<int?> ResolveFallbackAnchorPostIdAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand(
            """SELECT "Id" FROM public."Posts" ORDER BY "Id" ASC LIMIT 1;""",
            connection);
        var result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? null : Convert.ToInt32(result);
    }

    private static async Task DispatchCommentNotificationsAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int postId,
        int postOwnerId,
        string postTitle,
        long createdCommentId,
        long? parentCommentId,
        int commenterUserId,
        string commenterName,
        CancellationToken cancellationToken)
    {
        var notifiedUserIds = new HashSet<int> { commenterUserId };
        var safeCommentId = createdCommentId <= int.MaxValue ? (int?)createdCommentId : null;

        if (parentCommentId.HasValue)
        {
            await using var parentCmd = new NpgsqlCommand(
                """SELECT "UserId" FROM public."PostComments" WHERE "Id" = @parentId;""",
                connection,
                transaction);
            parentCmd.WithNullableBigInt("parentId", parentCommentId.Value);
            var parentOwnerObj = await parentCmd.ExecuteScalarAsync(cancellationToken);
            if (parentOwnerObj is not null and not DBNull)
            {
                var parentOwnerId = Convert.ToInt32(parentOwnerObj);
                if (notifiedUserIds.Add(parentOwnerId))
                {
                    await InsertNotificationInTransactionAsync(
                        connection,
                        transaction,
                        parentOwnerId,
                        NotificationType.CommentReply,
                        "New reply on your comment",
                        $"{commenterName} replied to your comment on \"{postTitle}\".",
                        postId.ToString(),
                        safeCommentId,
                        commenterUserId,
                        cancellationToken);
                }
            }
        }

        if (notifiedUserIds.Add(postOwnerId))
        {
            await InsertNotificationInTransactionAsync(
                connection,
                transaction,
                postOwnerId,
                NotificationType.PostComment,
                "New comment on your post",
                $"{commenterName} commented on \"{postTitle}\".",
                postId.ToString(),
                safeCommentId,
                commenterUserId,
                cancellationToken);
        }
    }

    private static async Task InsertNotificationInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int recipientUserId,
        NotificationType type,
        string title,
        string message,
        string relatedPostId,
        int? relatedCommentId,
        int relatedUserId,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."Notification"
                ("UserId", "Type", "Title", "Message", "IsRead", "RelatedPostId", "RelatedCommentId", "RelatedUserId")
            VALUES (@userId, @type, @title, @message, FALSE, @relatedPostId, @relatedCommentId, @relatedUserId);
            """, connection, transaction);
        cmd
            .WithNullableInt("userId", recipientUserId)
            .WithNullableText("type", EnumDatabaseMapper.ToDatabaseValue(type))
            .WithNullableText("title", title)
            .WithNullableText("message", message)
            .WithNullableText("relatedPostId", relatedPostId)
            .WithNullableInt("relatedCommentId", relatedCommentId)
            .WithNullableInt("relatedUserId", relatedUserId);

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }
}

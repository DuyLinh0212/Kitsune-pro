using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Community;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Community;

public sealed class CommunityReadRepository(IDatabaseConnectionFactory connectionFactory)
    : ICommunityReadRepository
{
    public async Task<PagedResult<CommunityPostSummaryDto>> SearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<CommunityPostSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        var orderClause = query.SortOrder == PostSortOrder.MostLiked
            ? """p."LikesCount" DESC, p."CreatedAt" DESC"""
            : """p."CreatedAt" DESC""";

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Posts" p
            WHERE (@keyword IS NULL OR p."Title" ILIKE @keyword OR p."Content" ILIKE @keyword);
            """, connection))
        {
            countCmd.WithNullableText("keyword", keywordPattern);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<CommunityPostSummaryDto>([], 0, page, pageSize);
        }

        var posts = new List<CommunityPostSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand($"""
            SELECT
                p."Id", p."Title", LEFT(p."Content", 220),
                COALESCE(NULLIF(u."FullName", ''), u."Username", 'User'),
                p."LikesCount",
                (SELECT COUNT(*)::int FROM public."PostComments" pc WHERE pc."PostId" = p."Id"),
                p."CreatedAt",
                p."UserId", u."AvatarUrl", p."QuizId", q."Title", p."ImageUrl"
            FROM public."Posts" p
            LEFT JOIN public."Users" u ON u."Id" = p."UserId"
            LEFT JOIN public."Quizzes" q ON q."Id" = p."QuizId"
            WHERE (@keyword IS NULL OR p."Title" ILIKE @keyword OR p."Content" ILIKE @keyword)
            ORDER BY {orderClause}
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                posts.Add(new CommunityPostSummaryDto(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetInt32(4),
                    reader.GetInt32(5),
                    reader.GetDateTime(6),
                    reader.GetInt32(7),
                    reader.GetNullableString(8),
                    reader.GetNullableInt32(9),
                    reader.GetNullableString(10),
                    reader.GetNullableString(11)));
            }
        }

        return new PagedResult<CommunityPostSummaryDto>(posts, totalCount, page, pageSize);
    }

    public async Task<CommunityPostDetailDto?> GetCommunityPostByIdAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                p."Id", p."UserId", p."Title", p."Content",
                COALESCE(NULLIF(u."FullName", ''), u."Username", 'User'),
                u."AvatarUrl", p."LikesCount",
                (SELECT COUNT(*)::int FROM public."PostComments" pc WHERE pc."PostId" = p."Id"),
                p."QuizId", q."Title", p."ImageUrl", p."CreatedAt"
            FROM public."Posts" p
            LEFT JOIN public."Users" u ON u."Id" = p."UserId"
            LEFT JOIN public."Quizzes" q ON q."Id" = p."QuizId"
            WHERE p."Id" = @postId;
            """, connection);
        command.WithNullableInt("postId", postId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new CommunityPostDetailDto(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetNullableString(5),
            reader.GetInt32(6),
            reader.GetInt32(7),
            reader.GetNullableInt32(8),
            reader.GetNullableString(9),
            reader.GetNullableString(10),
            reader.GetDateTime(11));
    }

    public async Task<IReadOnlyList<PostCommentNodeDto>> GetNestedCommentsByPostIdAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                pc."Id", pc."PostId", pc."UserId",
                COALESCE(NULLIF(u."FullName", ''), u."Username", 'User'),
                u."AvatarUrl", pc."Content", pc."ParentCommentId",
                pc."LikesCount", pc."ImageUrl", pc."CreatedAt"
            FROM public."PostComments" pc
            LEFT JOIN public."Users" u ON u."Id" = pc."UserId"
            WHERE pc."PostId" = @postId
            ORDER BY pc."CreatedAt" ASC, pc."Id" ASC;
            """, connection);
        command.WithNullableInt("postId", postId);

        var flatComments = new List<PostCommentNodeDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            flatComments.Add(new PostCommentNodeDto(
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetInt64(2),
                reader.GetString(3),
                reader.GetNullableString(4),
                reader.GetString(5),
                reader.GetNullableInt64(6),
                reader.GetInt32(7),
                reader.GetNullableString(8),
                reader.GetFieldValue<DateTimeOffset>(9),
                []));
        }

        return BuildTwoLevelCommentTree(flatComments);
    }

    public async Task<IReadOnlyList<ItemCommentDto>> GetItemCommentsByTargetAsync(
        long? vocabularyId,
        long? kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                c."Id", c."UserId", c."PostId", c."VocabularyId", c."KanjiId", c."Content",
                COALESCE(NULLIF(u."FullName", ''), u."Username", 'User'),
                u."AvatarUrl", c."CreatedAt"
            FROM public."Comments" c
            LEFT JOIN public."Users" u ON u."Id" = c."UserId"
            WHERE (@vocabularyId IS NOT NULL AND c."VocabularyId" = @vocabularyId)
               OR (@kanjiId IS NOT NULL AND c."KanjiId" = @kanjiId)
            ORDER BY c."CreatedAt" DESC;
            """, connection);
        command
            .WithNullableBigInt("vocabularyId", vocabularyId)
            .WithNullableBigInt("kanjiId", kanjiId);

        var comments = new List<ItemCommentDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var userId = reader.GetInt32(1);
            comments.Add(new ItemCommentDto(
                reader.GetInt32(0),
                userId,
                reader.GetInt32(2),
                reader.GetNullableInt64(3),
                reader.GetNullableInt64(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetNullableString(7),
                currentUserId.HasValue && userId == currentUserId.Value,
                reader.GetDateTime(8)));
        }

        return comments;
    }

    public async Task<NotificationFeedDto> GetNotificationsForUserAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new NotificationFeedDto(0, []);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                "Id", "UserId", "Type", "Title", "Message", "IsRead",
                "RelatedPostId", "RelatedCommentId", "RelatedUserId", "CreatedAt"
            FROM public."Notification"
            WHERE "UserId" = @userId
            ORDER BY "CreatedAt" DESC
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableInt("limit", limit);

        var items = new List<NotificationDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new NotificationDto(
                reader.GetInt32(0),
                reader.GetInt32(1),
                EnumDatabaseMapper.ParseNotificationType(reader.GetString(2)),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetBoolean(5),
                reader.GetNullableString(6),
                reader.GetNullableInt32(7),
                reader.GetNullableInt32(8),
                reader.GetFieldValue<DateTimeOffset>(9)));
        }

        var unreadCount = items.Count(item => !item.IsRead);
        return new NotificationFeedDto(unreadCount, items);
    }

    private static IReadOnlyList<PostCommentNodeDto> BuildTwoLevelCommentTree(
        IReadOnlyList<PostCommentNodeDto> flatComments)
    {
        var repliesByParent = flatComments
            .Where(comment => comment.ParentCommentId.HasValue)
            .GroupBy(comment => comment.ParentCommentId!.Value)
            .ToDictionary(group => group.Key, group => (IReadOnlyList<PostCommentNodeDto>)group.ToList());

        return flatComments
            .Where(comment => !comment.ParentCommentId.HasValue)
            .Select(root => repliesByParent.TryGetValue(root.Id, out var replies)
                ? root with { Replies = replies }
                : root)
            .ToList();
    }
}

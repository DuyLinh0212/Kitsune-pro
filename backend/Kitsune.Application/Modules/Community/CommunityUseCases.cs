using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Common;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Community;

public sealed record CommunityPostSummaryDto(
    int Id,
    string Title,
    string Excerpt,
    string AuthorName,
    int LikesCount,
    int CommentsCount,
    DateTime CreatedAt,
    int UserId = 0,
    string? AuthorAvatarUrl = null,
    int? QuizId = null,
    string? QuizTitle = null,
    string? ImageUrl = null);

public sealed record CommunityPostDetailDto(
    int Id,
    int UserId,
    string Title,
    string Content,
    string AuthorName,
    string? AuthorAvatarUrl,
    int LikesCount,
    int CommentsCount,
    int? QuizId,
    string? QuizTitle,
    string? ImageUrl,
    DateTime CreatedAt);

public sealed record PostCommentNodeDto(
    long Id,
    long PostId,
    long UserId,
    string AuthorName,
    string? AuthorAvatarUrl,
    string Content,
    long? ParentCommentId,
    int LikesCount,
    string? ImageUrl,
    DateTimeOffset CreatedAt,
    IReadOnlyList<PostCommentNodeDto> Replies);

public sealed record ItemCommentDto(
    int Id,
    int UserId,
    int PostId,
    long? VocabularyId,
    long? KanjiId,
    string Content,
    string AuthorName,
    string? AuthorAvatarUrl,
    bool IsOwn,
    DateTime CreatedAt);

public sealed record NotificationDto(
    int Id,
    int UserId,
    NotificationType Type,
    string Title,
    string Message,
    bool IsRead,
    string? RelatedPostId,
    int? RelatedCommentId,
    int? RelatedUserId,
    DateTimeOffset CreatedAt);

public sealed record NotificationFeedDto(
    int UnreadCount,
    IReadOnlyList<NotificationDto> Items);

public sealed record SearchCommunityPostsByFilterQuery(
    string? Keyword,
    PostSortOrder SortOrder,
    PagedRequest Pagination);

public sealed record CreateCommunityPostCommand(
    string Title,
    string Content,
    int? QuizId,
    string? ImageUrl);

public sealed record CreatePostCommentCommand(
    string Content,
    long? ParentCommentId,
    string? ImageUrl);

public sealed record CreateItemCommentCommand(
    long? VocabularyId,
    long? KanjiId,
    int? PostId,
    string Content);

public sealed record CreateNotificationCommand(
    int TargetUserId,
    NotificationType Type,
    string Title,
    string Message,
    string? RelatedPostId = null,
    int? RelatedCommentId = null,
    int? RelatedUserId = null);

public interface ICommunityReadRepository
{
    Task<PagedResult<CommunityPostSummaryDto>> SearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<CommunityPostDetailDto?> GetCommunityPostByIdAsync(
        int postId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PostCommentNodeDto>> GetNestedCommentsByPostIdAsync(
        int postId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ItemCommentDto>> GetItemCommentsByTargetAsync(
        long? vocabularyId,
        long? kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<NotificationFeedDto> GetNotificationsForUserAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default);
}

public interface ICommunityWriteRepository
{
    Task<CommunityPostDetailDto> CreateCommunityPostAsync(
        int authorUserId,
        CreateCommunityPostCommand command,
        CancellationToken cancellationToken = default);

    Task<int?> IncrementCommunityPostLikesAsync(
        int postId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteCommunityPostAsync(
        int postId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<PostCommentNodeDto?> CreatePostCommentAndNotifyAsync(
        int postId,
        int authorUserId,
        CreatePostCommentCommand command,
        CancellationToken cancellationToken = default);

    Task<int?> IncrementPostCommentLikesAsync(
        long commentId,
        CancellationToken cancellationToken = default);

    Task<bool> DeletePostCommentAsync(
        long commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<ItemCommentDto?> CreateItemCommentAsync(
        int authorUserId,
        CreateItemCommentCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteItemCommentAsync(
        int commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<bool> MarkNotificationAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default);

    Task<int> MarkAllNotificationsAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<NotificationDto> CreateNotificationAsync(
        CreateNotificationCommand command,
        CancellationToken cancellationToken = default);
}

public sealed class CommunityApplicationService(
    ICommunityReadRepository readRepository,
    ICommunityWriteRepository writeRepository)
{
    public Task<PagedResult<CommunityPostSummaryDto>> SearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchCommunityPostsByFilterAsync(query, cancellationToken);

    public async Task<Result<CommunityPostDetailDto>> GetCommunityPostByIdAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        var post = await readRepository.GetCommunityPostByIdAsync(postId, cancellationToken);
        return post is null
            ? Result.Failure<CommunityPostDetailDto>(new Error("Community.NotFound", "Post was not found."))
            : Result.Success(post);
    }

    public async Task<Result<CommunityPostDetailDto>> CreateCommunityPostAsync(
        int authorUserId,
        CreateCommunityPostCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Content))
        {
            return Result.Failure<CommunityPostDetailDto>(
                new Error("Validation.Post", "Post title and content are required."));
        }

        var created = await writeRepository.CreateCommunityPostAsync(authorUserId, command, cancellationToken);
        return Result.Success(created);
    }

    public async Task<Result<int>> IncrementCommunityPostLikesAsync(
        int postId,
        CancellationToken cancellationToken = default)
    {
        var likesCount = await writeRepository.IncrementCommunityPostLikesAsync(postId, cancellationToken);
        return likesCount is null
            ? Result.Failure<int>(new Error("Community.NotFound", "Post was not found."))
            : Result.Success(likesCount.Value);
    }

    public async Task<Result> DeleteCommunityPostAsync(
        int postId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var deleted = await writeRepository.DeleteCommunityPostAsync(postId, requesterUserId, isAdmin, cancellationToken);
        return deleted
            ? Result.Success()
            : Result.Failure(new Error("Community.NotFound", "Post was not found or access was denied."));
    }

    public Task<IReadOnlyList<PostCommentNodeDto>> GetNestedCommentsByPostIdAsync(
        int postId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetNestedCommentsByPostIdAsync(postId, cancellationToken);

    public async Task<Result<PostCommentNodeDto>> CreatePostCommentAsync(
        int postId,
        int authorUserId,
        CreatePostCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Content))
        {
            return Result.Failure<PostCommentNodeDto>(
                new Error("Validation.Comment", "Comment content is required."));
        }

        var created = await writeRepository.CreatePostCommentAndNotifyAsync(
            postId,
            authorUserId,
            command,
            cancellationToken);

        return created is null
            ? Result.Failure<PostCommentNodeDto>(new Error("Community.NotFound", "Target post was not found."))
            : Result.Success(created);
    }

    public async Task<Result<int>> IncrementPostCommentLikesAsync(
        long commentId,
        CancellationToken cancellationToken = default)
    {
        var likes = await writeRepository.IncrementPostCommentLikesAsync(commentId, cancellationToken);
        return likes is null
            ? Result.Failure<int>(new Error("Community.NotFound", "Comment was not found."))
            : Result.Success(likes.Value);
    }

    public async Task<Result> DeletePostCommentAsync(
        long commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var deleted = await writeRepository.DeletePostCommentAsync(commentId, requesterUserId, isAdmin, cancellationToken);
        return deleted
            ? Result.Success()
            : Result.Failure(new Error("Community.NotFound", "Comment was not found or access was denied."));
    }

    public Task<IReadOnlyList<ItemCommentDto>> GetItemCommentsByTargetAsync(
        long? vocabularyId,
        long? kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (vocabularyId.HasValue == kanjiId.HasValue)
        {
            return Task.FromResult<IReadOnlyList<ItemCommentDto>>([]);
        }

        return readRepository.GetItemCommentsByTargetAsync(vocabularyId, kanjiId, currentUserId, cancellationToken);
    }

    public async Task<Result<ItemCommentDto>> CreateItemCommentAsync(
        int authorUserId,
        CreateItemCommentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Content) ||
            command.VocabularyId.HasValue == command.KanjiId.HasValue)
        {
            return Result.Failure<ItemCommentDto>(
                new Error("Validation.ItemComment", "Provide comment content and exactly one of vocabularyId or kanjiId."));
        }

        var created = await writeRepository.CreateItemCommentAsync(authorUserId, command, cancellationToken);
        return created is null
            ? Result.Failure<ItemCommentDto>(
                new Error("Community.PostAnchorMissing", "A valid post reference is required for item comments."))
            : Result.Success(created);
    }

    public async Task<Result> DeleteItemCommentAsync(
        int commentId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var deleted = await writeRepository.DeleteItemCommentAsync(commentId, requesterUserId, isAdmin, cancellationToken);
        return deleted
            ? Result.Success()
            : Result.Failure(new Error("Community.NotFound", "Item comment was not found or access was denied."));
    }

    public Task<NotificationFeedDto> GetNotificationsForUserAsync(
        int userId,
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetNotificationsForUserAsync(userId, Math.Clamp(limit, 1, 100), cancellationToken);

    public async Task<Result> MarkNotificationAsReadAsync(
        int notificationId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.MarkNotificationAsReadAsync(notificationId, userId, cancellationToken);
        return updated
            ? Result.Success()
            : Result.Failure(new Error("Community.NotFound", "Notification was not found."));
    }

    public Task<int> MarkAllNotificationsAsReadAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        writeRepository.MarkAllNotificationsAsReadAsync(userId, cancellationToken);

    public async Task<Result<NotificationDto>> CreateNotificationAsync(
        CreateNotificationCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Message))
        {
            return Result.Failure<NotificationDto>(
                new Error("Validation.Notification", "Notification title and message are required."));
        }

        var created = await writeRepository.CreateNotificationAsync(command, cancellationToken);
        return Result.Success(created);
    }
}

public sealed class SearchCommunityPostsByFilterHandler(ICommunityReadRepository repository)
{
    public Task<PagedResult<CommunityPostSummaryDto>> HandleSearchCommunityPostsByFilterAsync(
        SearchCommunityPostsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchCommunityPostsByFilterAsync(query, cancellationToken);
}

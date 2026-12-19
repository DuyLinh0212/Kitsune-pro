using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Community;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class CommunityEndpoints
{
    public static IEndpointRouteBuilder MapCommunityEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/community").WithTags("Community");

        MapPostRoutes(group);
        MapItemCommentRoutes(group);
        MapNotificationRoutes(group);

        return endpoints;
    }

    private static void MapPostRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/posts", SearchCommunityPostsByFilterAsync)
            .WithName("SearchCommunityPostsByFilter")
            .AllowAnonymous();

        group.MapGet("/posts/{postId:int}", GetCommunityPostByIdAsync)
            .WithName("GetCommunityPostById")
            .AllowAnonymous();

        group.MapPost("/posts", CreateCommunityPostAsync)
            .WithName("CreateCommunityPost")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/posts/{postId:int}/like", IncrementCommunityPostLikesAsync)
            .WithName("IncrementCommunityPostLikes")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/posts/{postId:int}", DeleteCommunityPostAsync)
            .WithName("DeleteCommunityPost")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/posts/{postId:int}/comments", GetNestedCommentsByPostIdAsync)
            .WithName("GetNestedCommentsByPostId")
            .AllowAnonymous();

        group.MapPost("/posts/{postId:int}/comments", CreatePostCommentAsync)
            .WithName("CreatePostComment")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/comments/{commentId:long}/like", IncrementPostCommentLikesAsync)
            .WithName("IncrementPostCommentLikes")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/comments/{commentId:long}", DeletePostCommentAsync)
            .WithName("DeletePostComment")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapItemCommentRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/item-comments", GetItemCommentsByTargetAsync)
            .WithName("GetItemCommentsByTarget")
            .AllowAnonymous();

        group.MapPost("/item-comments", CreateItemCommentAsync)
            .WithName("CreateItemComment")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/item-comments/{commentId:int}", DeleteItemCommentAsync)
            .WithName("DeleteItemComment")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapNotificationRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/notifications", GetCurrentUserNotificationsAsync)
            .WithName("GetCurrentUserNotifications")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/notifications/{notificationId:int}/read", MarkNotificationAsReadAsync)
            .WithName("MarkNotificationAsRead")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/notifications/read-all", MarkAllNotificationsAsReadAsync)
            .WithName("MarkAllNotificationsAsRead")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/notifications", CreateNotificationAsync)
            .WithName("CreateNotification")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);
    }

    private static async Task<IResult> SearchCommunityPostsByFilterAsync(
        string? keyword,
        PostSortOrder? sortOrder,
        int? page,
        int? pageSize,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var query = new SearchCommunityPostsByFilterQuery(
            keyword,
            sortOrder ?? PostSortOrder.Newest,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await service.SearchCommunityPostsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> GetCommunityPostByIdAsync(
        int postId,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.GetCommunityPostByIdAsync(postId, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> CreateCommunityPostAsync(
        CreateCommunityPostCommand command,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateCommunityPostAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/community/posts/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> IncrementCommunityPostLikesAsync(
        int postId,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.IncrementCommunityPostLikesAsync(postId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(new { postId, likesCount = result.Value })
            : result.ToHttpResult();
    }

    private static async Task<IResult> DeleteCommunityPostAsync(
        int postId,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteCommunityPostAsync(
            postId,
            currentUser.RequireUserId(),
            currentUser.IsAdmin,
            cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetNestedCommentsByPostIdAsync(
        int postId,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var comments = await service.GetNestedCommentsByPostIdAsync(postId, cancellationToken);
        return TypedResults.Ok(comments);
    }

    private static async Task<IResult> CreatePostCommentAsync(
        int postId,
        CreatePostCommentCommand command,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreatePostCommentAsync(
            postId,
            currentUser.RequireUserId(),
            command,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/community/posts/{postId}/comments", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> IncrementPostCommentLikesAsync(
        long commentId,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.IncrementPostCommentLikesAsync(commentId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Ok(new { commentId, likesCount = result.Value })
            : result.ToHttpResult();
    }

    private static async Task<IResult> DeletePostCommentAsync(
        long commentId,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeletePostCommentAsync(
            commentId,
            currentUser.RequireUserId(),
            currentUser.IsAdmin,
            cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetItemCommentsByTargetAsync(
        long? vocabularyId,
        long? kanjiId,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var comments = await service.GetItemCommentsByTargetAsync(
            vocabularyId,
            kanjiId,
            currentUser.UserId,
            cancellationToken);
        return TypedResults.Ok(comments);
    }

    private static async Task<IResult> CreateItemCommentAsync(
        CreateItemCommentCommand command,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateItemCommentAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/community/item-comments/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> DeleteItemCommentAsync(
        int commentId,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteItemCommentAsync(
            commentId,
            currentUser.RequireUserId(),
            currentUser.IsAdmin,
            cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetCurrentUserNotificationsAsync(
        int? limit,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var feed = await service.GetNotificationsForUserAsync(
            currentUser.RequireUserId(),
            limit ?? 50,
            cancellationToken);
        return TypedResults.Ok(feed);
    }

    private static async Task<IResult> MarkNotificationAsReadAsync(
        int notificationId,
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.MarkNotificationAsReadAsync(
            notificationId,
            currentUser.RequireUserId(),
            cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> MarkAllNotificationsAsReadAsync(
        ICurrentUserAccessor currentUser,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var updatedCount = await service.MarkAllNotificationsAsReadAsync(currentUser.RequireUserId(), cancellationToken);
        return TypedResults.Ok(new { updatedCount });
    }

    private static async Task<IResult> CreateNotificationAsync(
        CreateNotificationCommand command,
        CommunityApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateNotificationAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/community/notifications/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }
}

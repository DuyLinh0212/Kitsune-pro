using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Learning;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class LearningEndpoints
{
    public static IEndpointRouteBuilder MapLearningEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/learning").WithTags("Learning");

        MapTopicAndLessonRoutes(group);
        MapSrsRoutes(group);
        MapMinigameRoutes(group);
        MapKnowledgeGraphRoutes(group);
        MapStatsAndLeaderboardRoutes(group);

        return endpoints;
    }

    private static void MapTopicAndLessonRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/topics", SearchLearningTopicsByFilterAsync)
            .WithName("SearchLearningTopicsByFilter")
            .AllowAnonymous();

        group.MapPost("/topics", CreateTopicAsync)
            .WithName("CreateLearningTopic")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/topics/{topicId:long}", UpdateTopicAsync)
            .WithName("UpdateLearningTopic")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/topics/{topicId:long}/publish", SetTopicPublishStatusAsync)
            .WithName("SetTopicPublishStatus")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/topics/{topicId:long}", DeleteDraftTopicAsync)
            .WithName("DeleteDraftTopic")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapGet("/topics/{topicId:long}/lessons", GetLessonsByTopicIdAsync)
            .WithName("GetLessonsByTopicId")
            .AllowAnonymous();

        group.MapGet("/lessons/{lessonId:long}", GetLessonDetailByIdAsync)
            .WithName("GetLessonDetailById")
            .AllowAnonymous();

        group.MapPut("/lessons/{lessonId:long}/progress", UpsertUserLessonProgressAsync)
            .WithName("UpsertUserLessonProgress")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/lessons", CreateLessonAsync)
            .WithName("CreateLearningLesson")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/lessons/{lessonId:long}", UpdateLessonAsync)
            .WithName("UpdateLearningLesson")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/lessons/{lessonId:long}/publish", SetLessonPublishStatusAsync)
            .WithName("SetLessonPublishStatus")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/lessons/{lessonId:long}", DeleteDraftLessonAsync)
            .WithName("DeleteDraftLesson")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPost("/lessons/{lessonId:long}/items", AddCatalogItemsToLessonAsync)
            .WithName("AddCatalogItemsToLesson")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/lessons/items/{lessonItemId:long}", RemoveLessonItemAsync)
            .WithName("RemoveLessonItem")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);
    }

    private static void MapSrsRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/srs/due-summary", GetGlobalSrsDueSummaryAsync)
            .WithName("GetGlobalSrsDueSummary")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/srs/sessions/global", GetGlobalSrsSessionAsync)
            .WithName("GetGlobalSrsSession")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/srs/sessions/folder/{folderId:int}", GetFolderSrsSessionAsync)
            .WithName("GetFolderSrsSession")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/srs/sessions/lesson/{lessonId:long}", GetLessonSrsSessionAsync)
            .WithName("GetLessonSrsSession")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/srs/overview", GetSrsStatsOverviewAsync)
            .WithName("GetSrsStatsOverview")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/srs/cards/{cardId:int}/flashcard-complete", CompleteFlashcardReviewAsync)
            .WithName("CompleteFlashcardReview")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/srs/cards/{cardId:int}/review", SubmitSrsQuizReviewAsync)
            .WithName("SubmitSrsQuizReview")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapMinigameRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/minigames/vocabulary", GetRandomMinigameVocabulariesAsync)
            .WithName("GetRandomMinigameVocabularies")
            .AllowAnonymous();

        group.MapPost("/minigames/sessions", RecordMinigameSessionAsync)
            .WithName("RecordMinigameSession")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapKnowledgeGraphRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/knowledge/skills", GetAllKnowledgeSkillsAsync)
            .WithName("GetAllKnowledgeSkills")
            .AllowAnonymous();

        group.MapPost("/knowledge/evidence/batch", IngestLearningEvidenceBatchAsync)
            .WithName("IngestLearningEvidenceBatch")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/knowledge/profile", GetUserKnowledgeGraphProfileAsync)
            .WithName("GetUserKnowledgeGraphProfile")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/knowledge/exams/{attemptId:long}", GetExamAttemptKnowledgeGraphAsync)
            .WithName("GetExamAttemptKnowledgeGraph")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapStatsAndLeaderboardRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/stats/me", GetCurrentUserLearningStatsAsync)
            .WithName("GetCurrentUserLearningStats")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/leaderboard", GetQuizLeaderboardAsync)
            .WithName("GetQuizLeaderboard")
            .AllowAnonymous();
    }

    private static async Task<IResult> SearchLearningTopicsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        TopicPublishFilter? publishFilter,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken)
    {
        var effectivePublishFilter = currentUser.IsAdmin
            ? publishFilter ?? TopicPublishFilter.All
            : TopicPublishFilter.Published;

        var query = new SearchLearningTopicsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            effectivePublishFilter,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            currentUser.UserId);

        return TypedResults.Ok(await service.SearchLearningTopicsByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> CreateTopicAsync(
        CreateLearningTopicCommand command,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateTopicAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/learning/topics/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateTopicAsync(
        long topicId,
        UpdateLearningTopicCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateTopicAsync(topicId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> SetTopicPublishStatusAsync(
        long topicId,
        PublishFlagCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SetTopicPublishStatusAsync(topicId, command.IsPublished, cancellationToken)).ToHttpResult();

    private static async Task<IResult> DeleteDraftTopicAsync(
        long topicId,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteDraftTopicAsync(topicId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetLessonsByTopicIdAsync(
        long topicId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetLessonsByTopicIdAsync(topicId, currentUser.UserId, currentUser.IsAdmin, cancellationToken));

    private static async Task<IResult> GetLessonDetailByIdAsync(
        long lessonId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetLessonDetailByIdAsync(lessonId, currentUser.UserId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> UpsertUserLessonProgressAsync(
        long lessonId,
        UpsertUserLessonProgressCommand command,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpsertUserLessonProgressAsync(currentUser.RequireUserId(), lessonId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateLessonAsync(
        CreateLearningLessonCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateLessonAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/learning/lessons/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateLessonAsync(
        long lessonId,
        UpdateLearningLessonCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateLessonAsync(lessonId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> SetLessonPublishStatusAsync(
        long lessonId,
        PublishFlagCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SetLessonPublishStatusAsync(lessonId, command.IsPublished, cancellationToken)).ToHttpResult();

    private static async Task<IResult> DeleteDraftLessonAsync(
        long lessonId,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteDraftLessonAsync(lessonId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> AddCatalogItemsToLessonAsync(
        long lessonId,
        AddLessonItemCommand command,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.AddCatalogItemsToLessonAsync(lessonId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> RemoveLessonItemAsync(
        long lessonItemId,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.RemoveLessonItemAsync(lessonItemId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetGlobalSrsDueSummaryAsync(
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetGlobalSrsDueSummaryAsync(currentUser.RequireUserId(), cancellationToken));

    private static async Task<IResult> GetGlobalSrsSessionAsync(
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetGlobalSrsSessionAsync(currentUser.RequireUserId(), cancellationToken));

    private static async Task<IResult> GetFolderSrsSessionAsync(
        int folderId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetFolderSrsSessionAsync(currentUser.RequireUserId(), folderId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetLessonSrsSessionAsync(
        long lessonId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetLessonSrsSessionAsync(currentUser.RequireUserId(), lessonId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetSrsStatsOverviewAsync(
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetSrsStatsOverviewAsync(currentUser.RequireUserId(), cancellationToken));

    private static async Task<IResult> CompleteFlashcardReviewAsync(
        int cardId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.CompleteFlashcardReviewAsync(currentUser.RequireUserId(), cardId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> SubmitSrsQuizReviewAsync(
        int cardId,
        SubmitSrsQuizReviewCommand command,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SubmitSrsQuizReviewAsync(currentUser.RequireUserId(), cardId, command.IsCorrect, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> GetRandomMinigameVocabulariesAsync(
        int? limit,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetRandomMinigameVocabulariesAsync(limit ?? 20, cancellationToken));

    private static async Task<IResult> RecordMinigameSessionAsync(
        RecordMinigameSessionCommand command,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken)
    {
        var session = await service.RecordMinigameSessionAsync(currentUser.RequireUserId(), command, cancellationToken);
        return TypedResults.Created($"/api/learning/minigames/sessions/{session.Id}", session);
    }

    private static async Task<IResult> GetAllKnowledgeSkillsAsync(
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetAllKnowledgeSkillsAsync(cancellationToken));

    private static async Task<IResult> IngestLearningEvidenceBatchAsync(
        IngestLearningEvidenceBatchCommand command,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.IngestLearningEvidenceBatchAsync(currentUser.RequireUserId(), command, cancellationToken));

    private static async Task<IResult> GetUserKnowledgeGraphProfileAsync(
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetUserKnowledgeGraphProfileAsync(currentUser.RequireUserId(), cancellationToken));

    private static async Task<IResult> GetExamAttemptKnowledgeGraphAsync(
        long attemptId,
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetExamAttemptKnowledgeGraphAsync(currentUser.RequireUserId(), attemptId, cancellationToken));

    private static async Task<IResult> GetCurrentUserLearningStatsAsync(
        ICurrentUserAccessor currentUser,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetCurrentUserLearningStatsAsync(currentUser.RequireUserId(), cancellationToken));

    private static async Task<IResult> GetQuizLeaderboardAsync(
        int? limit,
        LearningApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetQuizLeaderboardAsync(limit ?? 20, cancellationToken));
}

using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Assessment;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class AssessmentEndpoints
{
    public static IEndpointRouteBuilder MapAssessmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/assessment").WithTags("Assessment");

        MapQuizRoutes(group);
        MapExamRoutes(group);

        return endpoints;
    }

    private static void MapQuizRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/quiz-modes", GetAllQuizModesAsync)
            .WithName("GetAllQuizModes")
            .AllowAnonymous();

        group.MapGet("/quizzes", SearchQuizzesByFilterAsync)
            .WithName("SearchQuizzesByFilter")
            .AllowAnonymous();

        group.MapGet("/quizzes/{quizId:int}", GetQuizDetailWithQuestionsAsync)
            .WithName("GetQuizDetailWithQuestions")
            .AllowAnonymous();

        group.MapPost("/quizzes", CreateQuizDefinitionAsync)
            .WithName("CreateQuizDefinition")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/quizzes/{quizId:int}/visibility", SetQuizVisibilityAsync)
            .WithName("SetQuizVisibility")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/quizzes/{quizId:int}", DeleteQuizSafelyAsync)
            .WithName("DeleteQuizSafely")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/quizzes/{quizId:int}/attempts", SubmitQuizAttemptAsync)
            .WithName("SubmitQuizAttempt")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/quizzes/{quizId:int}/attempts", GetQuizAttemptHistoryAsync)
            .WithName("GetQuizAttemptHistory")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapExamRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/exams", SearchExamsByFilterAsync)
            .WithName("SearchExamsByFilter")
            .AllowAnonymous();

        group.MapGet("/exams/{examId:long}", GetExamDetailByIdAsync)
            .WithName("GetExamDetailById")
            .AllowAnonymous();

        group.MapPost("/exams", CreateExamWithQuestionsAsync)
            .WithName("CreateExamWithQuestions")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/exams/{examId:long}", UpdateExamMetadataAsync)
            .WithName("UpdateExamMetadata")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/exams/{examId:long}/visibility", SetExamVisibilityAsync)
            .WithName("SetExamVisibility")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/exams/{examId:long}", SoftDeleteExamAsync)
            .WithName("SoftDeleteExam")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/exams/{examId:long}/restore", RestoreExamAsync)
            .WithName("RestoreExam")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/exams/{examId:long}/permanent", PermanentlyDeleteExamAsync)
            .WithName("PermanentlyDeleteExam")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPost("/exams/{examId:long}/attempts", SubmitExamAttemptAsync)
            .WithName("SubmitExamAttempt")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/exams/attempts/me", GetUserExamAttemptHistoryAsync)
            .WithName("GetUserExamAttemptHistory")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/exams/attempts/{attemptId:long}", GetExamAttemptDetailAsync)
            .WithName("GetExamAttemptDetail")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static async Task<IResult> GetAllQuizModesAsync(
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetAllQuizModesAsync(cancellationToken));

    private static async Task<IResult> SearchQuizzesByFilterAsync(
        string? keyword,
        AssessmentVisibilityFilter? visibility,
        bool? mineOnly,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var isMine = (mineOnly ?? false) && currentUser.UserId.HasValue;
        var effectiveVisibility = isMine || currentUser.IsAdmin
            ? visibility ?? AssessmentVisibilityFilter.All
            : AssessmentVisibilityFilter.PublicOnly;

        var query = new SearchQuizzesByFilterQuery(
            keyword,
            effectiveVisibility,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            isMine,
            currentUser.UserId);

        return TypedResults.Ok(await service.SearchQuizzesByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> GetQuizDetailWithQuestionsAsync(
        int quizId,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetQuizDetailWithQuestionsAsync(quizId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateQuizDefinitionAsync(
        CreateQuizCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateQuizDefinitionAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/assessment/quizzes/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> SetQuizVisibilityAsync(
        int quizId,
        UpdateVisibilityCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SetQuizVisibilityAsync(quizId, currentUser.RequireUserId(), currentUser.IsAdmin, command.IsPublic, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> DeleteQuizSafelyAsync(
        int quizId,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteQuizSafelyAsync(quizId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> SubmitQuizAttemptAsync(
        int quizId,
        SubmitQuizAttemptCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.SubmitQuizAttemptAsync(quizId, currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/assessment/quizzes/{quizId}/attempts", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> GetQuizAttemptHistoryAsync(
        int quizId,
        bool? allUsers,
        int? limit,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        int? userFilter = (allUsers ?? false) && currentUser.IsAdmin ? null : currentUser.RequireUserId();
        var history = await service.GetQuizAttemptHistoryAsync(quizId, userFilter, limit ?? 30, cancellationToken);
        return TypedResults.Ok(history);
    }

    private static async Task<IResult> SearchExamsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        AssessmentVisibilityFilter? visibility,
        bool? mineOnly,
        bool? includeDeleted,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var isMine = (mineOnly ?? false) && currentUser.UserId.HasValue;
        var allowDeleted = (includeDeleted ?? false) && currentUser.IsAdmin;
        var effectiveVisibility = isMine || currentUser.IsAdmin
            ? visibility ?? AssessmentVisibilityFilter.All
            : AssessmentVisibilityFilter.PublicOnly;

        var query = new SearchExamsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            effectiveVisibility,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            isMine,
            allowDeleted,
            currentUser.UserId);

        return TypedResults.Ok(await service.SearchExamsByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> GetExamDetailByIdAsync(
        long examId,
        bool? includeAnswers,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetExamDetailByIdAsync(examId, includeAnswers ?? false, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateExamWithQuestionsAsync(
        CreateExamCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateExamWithQuestionsAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/assessment/exams/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateExamMetadataAsync(
        long examId,
        UpdateExamMetadataCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateExamMetadataAsync(examId, currentUser.RequireUserId(), currentUser.IsAdmin, command, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> SetExamVisibilityAsync(
        long examId,
        UpdateVisibilityCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SetExamVisibilityAsync(examId, currentUser.RequireUserId(), currentUser.IsAdmin, command.IsPublic, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> SoftDeleteExamAsync(
        long examId,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SoftDeleteExamAsync(examId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> RestoreExamAsync(
        long examId,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.RestoreExamAsync(examId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> PermanentlyDeleteExamAsync(
        long examId,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.PermanentlyDeleteExamAsync(examId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> SubmitExamAttemptAsync(
        long examId,
        SubmitExamAttemptCommand command,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.SubmitExamAttemptAsync(examId, currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/assessment/exams/attempts/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> GetUserExamAttemptHistoryAsync(
        int? limit,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetUserExamAttemptHistoryAsync(currentUser.RequireUserId(), limit ?? 30, cancellationToken));

    private static async Task<IResult> GetExamAttemptDetailAsync(
        long attemptId,
        ICurrentUserAccessor currentUser,
        AssessmentApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetExamAttemptDetailAsync(attemptId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();
}

using Kitsune.Api.Configuration;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Domain.Enums;

namespace Kitsune.Api.Endpoints.Modules;

public static class DictionaryEndpoints
{
    public static IEndpointRouteBuilder MapDictionaryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/dictionary").WithTags("Dictionary");

        MapReferenceRoutes(group);
        MapFolderRoutes(group);
        MapVocabularyRoutes(group);
        MapKanjiRoutes(group);
        MapGrammarRoutes(group);

        return endpoints;
    }

    private static void MapReferenceRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/languages", GetAllLanguagesAsync)
            .WithName("GetAllLanguages")
            .AllowAnonymous();

        group.MapGet("/radicals", GetAllRadicalsAsync)
            .WithName("GetAllRadicals")
            .AllowAnonymous();

        group.MapPost("/radicals", CreateRadicalAsync)
            .WithName("CreateRadical")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/radicals/{radicalId:int}", UpdateRadicalAsync)
            .WithName("UpdateRadical")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/radicals/{radicalId:int}", DeleteRadicalAsync)
            .WithName("DeleteRadical")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);
    }

    private static void MapFolderRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/folders", GetVocabularyFoldersAsync)
            .WithName("GetVocabularyFolders")
            .AllowAnonymous();

        group.MapGet("/folders/{folderId:int}", GetVocabularyFolderByIdAsync)
            .WithName("GetVocabularyFolderById")
            .AllowAnonymous();

        group.MapPost("/folders", CreateVocabularyFolderAsync)
            .WithName("CreateVocabularyFolder")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/folders/{folderId:int}", UpdateVocabularyFolderAsync)
            .WithName("UpdateVocabularyFolder")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/folders/{folderId:int}", DeleteVocabularyFolderAsync)
            .WithName("DeleteVocabularyFolder")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/folders/{folderId:int}/vocabularies/{vocabularyId:int}", MoveVocabularyToFolderAsync)
            .WithName("MoveVocabularyToFolder")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/folders/{folderId:int}/vocabularies/copy", CopyItemToVocabularyFolderAsync)
            .WithName("CopyItemToVocabularyFolder")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapVocabularyRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/vocabularies", SearchVocabulariesByFilterAsync)
            .WithName("SearchVocabulariesByFilter")
            .AllowAnonymous();

        group.MapGet("/vocabularies/search", SearchGlobalVocabulariesRankedAsync)
            .WithName("SearchGlobalVocabulariesRanked")
            .AllowAnonymous();

        group.MapGet("/vocabularies/random", GetRandomVocabulariesAsync)
            .WithName("GetRandomVocabularies")
            .AllowAnonymous();

        group.MapGet("/vocabularies/{vocabularyId:int}", GetVocabularyByIdAsync)
            .WithName("GetVocabularyById")
            .AllowAnonymous();

        group.MapPost("/vocabularies", CreateVocabularyAsync)
            .WithName("CreateVocabulary")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPatch("/vocabularies/{vocabularyId:int}", UpdateVocabularyAsync)
            .WithName("UpdateVocabulary")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapDelete("/vocabularies/{vocabularyId:int}", DeleteVocabularyAsync)
            .WithName("DeleteVocabulary")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/vocabularies/{vocabularyId:int}/bookmark", GetVocabularyBookmarkStatusAsync)
            .WithName("GetVocabularyBookmarkStatus")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/vocabularies/{vocabularyId:int}/bookmark/toggle", ToggleVocabularyBookmarkAsync)
            .WithName("ToggleVocabularyBookmark")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapGet("/vocabularies/{vocabularyId:int}/srs-status", GetVocabularySrsStatusAsync)
            .WithName("GetVocabularySrsStatus")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);

        group.MapPost("/vocabularies/{vocabularyId:int}/srs", AddVocabularyToSrsAsync)
            .WithName("AddVocabularyToSrs")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapKanjiRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/kanji", SearchKanjiByFilterAsync)
            .WithName("SearchKanjiByFilter")
            .AllowAnonymous();

        group.MapGet("/kanji/random", GetRandomKanjiAsync)
            .WithName("GetRandomKanji")
            .AllowAnonymous();

        group.MapGet("/kanji/by-character/{character}", GetKanjiByCharacterAsync)
            .WithName("GetKanjiByCharacter")
            .AllowAnonymous();

        group.MapGet("/kanji/{kanjiId:int}", GetKanjiByIdAsync)
            .WithName("GetKanjiById")
            .AllowAnonymous();

        group.MapPost("/kanji", CreateKanjiAsync)
            .WithName("CreateKanji")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/kanji/{kanjiId:int}", UpdateKanjiAsync)
            .WithName("UpdateKanji")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/kanji/{kanjiId:int}", DeleteKanjiAsync)
            .WithName("DeleteKanji")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPost("/kanji/{kanjiId:int}/bookmark/toggle", ToggleKanjiBookmarkAsync)
            .WithName("ToggleKanjiBookmark")
            .RequireAuthorization(AuthorizationPolicies.AuthenticatedUser);
    }

    private static void MapGrammarRoutes(RouteGroupBuilder group)
    {
        group.MapGet("/grammar", SearchGrammarPointsByFilterAsync)
            .WithName("SearchGrammarPointsByFilter")
            .AllowAnonymous();

        group.MapGet("/grammar/{grammarId:long}", GetGrammarPointByIdAsync)
            .WithName("GetGrammarPointById")
            .AllowAnonymous();

        group.MapPost("/grammar", CreateGrammarPointAsync)
            .WithName("CreateGrammarPoint")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPatch("/grammar/{grammarId:long}", UpdateGrammarPointAsync)
            .WithName("UpdateGrammarPoint")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapDelete("/grammar/{grammarId:long}", SoftDeleteGrammarPointAsync)
            .WithName("SoftDeleteGrammarPoint")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPost("/grammar/{grammarId:long}/restore", RestoreGrammarPointAsync)
            .WithName("RestoreGrammarPoint")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);
    }

    private static async Task<IResult> GetAllLanguagesAsync(
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetAllLanguagesAsync(cancellationToken));

    private static async Task<IResult> GetAllRadicalsAsync(
        string? keyword,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetAllRadicalsAsync(keyword, cancellationToken));

    private static async Task<IResult> CreateRadicalAsync(
        CreateRadicalCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRadicalAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/radicals/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateRadicalAsync(
        int radicalId,
        UpdateRadicalCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateRadicalAsync(radicalId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> DeleteRadicalAsync(
        int radicalId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteRadicalAsync(radicalId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetVocabularyFoldersAsync(
        int? userId,
        bool? includePublic,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var resolvedUserId = userId ?? currentUser.UserId;
        var resolvedIncludePublic = includePublic ?? !resolvedUserId.HasValue;
        return TypedResults.Ok(await service.GetVocabularyFoldersAsync(resolvedUserId, resolvedIncludePublic, cancellationToken));
    }

    private static async Task<IResult> GetVocabularyFolderByIdAsync(
        int folderId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetVocabularyFolderByIdAsync(folderId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateVocabularyFolderAsync(
        CreateVocabularyFolderCommand command,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateVocabularyFolderAsync(currentUser.RequireUserId(), command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/folders/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateVocabularyFolderAsync(
        int folderId,
        UpdateVocabularyFolderCommand command,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateVocabularyFolderAsync(folderId, currentUser.RequireUserId(), currentUser.IsAdmin, command, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> DeleteVocabularyFolderAsync(
        int folderId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteVocabularyFolderAsync(folderId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> MoveVocabularyToFolderAsync(
        int folderId,
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.MoveVocabularyToFolderAsync(folderId, vocabularyId, currentUser.RequireUserId(), currentUser.IsAdmin, cancellationToken))
            .ToHttpResult();

    private static async Task<IResult> CopyItemToVocabularyFolderAsync(
        int folderId,
        CopyItemToFolderCommand command,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CopyItemToVocabularyFolderAsync(
            folderId,
            currentUser.RequireUserId(),
            currentUser.IsAdmin,
            command,
            cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/vocabularies/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> SearchVocabulariesByFilterAsync(
        string? keyword,
        int? languageId,
        int? folderId,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var query = new SearchVocabulariesByFilterQuery(
            keyword,
            languageId,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            folderId,
            currentUser.UserId);
        return TypedResults.Ok(await service.SearchVocabulariesByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> SearchGlobalVocabulariesRankedAsync(
        string? keyword,
        int? limit,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.SearchGlobalVocabulariesRankedAsync(keyword, limit ?? 25, currentUser.UserId, cancellationToken));

    private static async Task<IResult> GetRandomVocabulariesAsync(
        int? limit,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetRandomVocabulariesAsync(limit ?? 20, cancellationToken));

    private static async Task<IResult> GetVocabularyByIdAsync(
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetVocabularyByIdAsync(vocabularyId, currentUser.UserId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateVocabularyAsync(
        CreateVocabularyCommand command,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateVocabularyAsync(command, currentUser.UserId, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/vocabularies/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateVocabularyAsync(
        int vocabularyId,
        UpdateVocabularyCommand command,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateVocabularyAsync(vocabularyId, command, currentUser.UserId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> DeleteVocabularyAsync(
        int vocabularyId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteVocabularyAsync(vocabularyId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetVocabularyBookmarkStatusAsync(
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetVocabularyBookmarkStatusAsync(currentUser.RequireUserId(), vocabularyId, cancellationToken));

    private static async Task<IResult> ToggleVocabularyBookmarkAsync(
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.ToggleVocabularyBookmarkAsync(currentUser.RequireUserId(), vocabularyId, cancellationToken));

    private static async Task<IResult> GetVocabularySrsStatusAsync(
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetVocabularySrsStatusAsync(currentUser.RequireUserId(), vocabularyId, cancellationToken));

    private static async Task<IResult> AddVocabularyToSrsAsync(
        int vocabularyId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.AddVocabularyToSrsAsync(currentUser.RequireUserId(), vocabularyId, cancellationToken));

    private static async Task<IResult> SearchKanjiByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        int? radicalId,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var query = new SearchKanjiByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            radicalId,
            currentUser.UserId);
        return TypedResults.Ok(await service.SearchKanjiByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> GetRandomKanjiAsync(
        int? limit,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.GetRandomKanjiAsync(limit ?? 40, cancellationToken));

    private static async Task<IResult> GetKanjiByCharacterAsync(
        string character,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetKanjiByCharacterAsync(character, currentUser.UserId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> GetKanjiByIdAsync(
        int kanjiId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetKanjiByIdAsync(kanjiId, currentUser.UserId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateKanjiAsync(
        CreateKanjiCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateKanjiAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/kanji/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateKanjiAsync(
        int kanjiId,
        UpdateKanjiCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateKanjiAsync(kanjiId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> DeleteKanjiAsync(
        int kanjiId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.DeleteKanjiAsync(kanjiId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> ToggleKanjiBookmarkAsync(
        int kanjiId,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        TypedResults.Ok(await service.ToggleKanjiBookmarkAsync(currentUser.RequireUserId(), kanjiId, cancellationToken));

    private static async Task<IResult> SearchGrammarPointsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        bool? includeDeleted,
        int? page,
        int? pageSize,
        ICurrentUserAccessor currentUser,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var allowDeleted = (includeDeleted ?? false) && currentUser.IsAdmin;
        var query = new SearchGrammarPointsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize),
            allowDeleted);
        return TypedResults.Ok(await service.SearchGrammarPointsByFilterAsync(query, cancellationToken));
    }

    private static async Task<IResult> GetGrammarPointByIdAsync(
        long grammarId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.GetGrammarPointByIdAsync(grammarId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> CreateGrammarPointAsync(
        CreateGrammarPointCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateGrammarPointAsync(command, cancellationToken);
        return result.IsSuccess
            ? TypedResults.Created($"/api/dictionary/grammar/{result.Value.Id}", result.Value)
            : result.ToHttpResult();
    }

    private static async Task<IResult> UpdateGrammarPointAsync(
        long grammarId,
        UpdateGrammarPointCommand command,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.UpdateGrammarPointAsync(grammarId, command, cancellationToken)).ToHttpResult();

    private static async Task<IResult> SoftDeleteGrammarPointAsync(
        long grammarId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.SoftDeleteGrammarPointAsync(grammarId, cancellationToken)).ToHttpResult();

    private static async Task<IResult> RestoreGrammarPointAsync(
        long grammarId,
        DictionaryApplicationService service,
        CancellationToken cancellationToken) =>
        (await service.RestoreGrammarPointAsync(grammarId, cancellationToken)).ToHttpResult();
}

using Kitsune.Modules.Dictionary.Application;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Kitsune.Modules.Dictionary.Presentation;

public static class DictionaryEndpoints
{
    public static IEndpointRouteBuilder MapDictionaryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/dictionary").WithTags("Dictionary");

        group.MapGet("/vocabularies", SearchVocabulariesByFilterAsync)
            .WithName("SearchVocabulariesByFilter");

        group.MapGet("/kanji", SearchKanjiByFilterAsync)
            .WithName("SearchKanjiByFilter");

        group.MapGet("/grammar", SearchGrammarPointsByFilterAsync)
            .WithName("SearchGrammarPointsByFilter");

        return endpoints;
    }

    private static async Task<IResult> SearchVocabulariesByFilterAsync(
        string? keyword,
        int? languageId,
        int? page,
        int? pageSize,
        SearchVocabulariesByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchVocabulariesByFilterQuery(
            keyword,
            languageId,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchVocabulariesByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> SearchKanjiByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        int? page,
        int? pageSize,
        SearchKanjiByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchKanjiByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchKanjiByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }

    private static async Task<IResult> SearchGrammarPointsByFilterAsync(
        string? keyword,
        JlptLevel? jlptLevel,
        int? page,
        int? pageSize,
        SearchGrammarPointsByFilterHandler handler,
        CancellationToken cancellationToken)
    {
        var query = new SearchGrammarPointsByFilterQuery(
            keyword,
            jlptLevel ?? JlptLevel.All,
            new PagedRequest(page ?? 1, pageSize ?? PagedRequest.DefaultPageSize));

        var result = await handler.HandleSearchGrammarPointsByFilterAsync(query, cancellationToken);
        return TypedResults.Ok(result);
    }
}

using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;

namespace Kitsune.Modules.Dictionary.Application;

public sealed record VocabularySummaryDto(
    int Id,
    string Word,
    string? Pronunciation,
    string Meaning,
    string? FolderName,
    string? LanguageCode);

public sealed record KanjiSummaryDto(
    int Id,
    string Character,
    string? Onyomi,
    string? Kunyomi,
    string AmHanViet,
    string Meaning,
    int StrokeCount,
    int? JlptLevel,
    string? RadicalCharacter);

public sealed record GrammarPointSummaryDto(
    long Id,
    string Title,
    string Meaning,
    string? Structure,
    int? JlptLevel,
    int ExampleCount);

public sealed record SearchVocabulariesByFilterQuery(
    string? Keyword,
    int? LanguageId,
    PagedRequest Pagination);

public sealed record SearchKanjiByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    PagedRequest Pagination);

public sealed record SearchGrammarPointsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    PagedRequest Pagination);

public interface IDictionaryReadRepository
{
    Task<PagedResult<VocabularySummaryDto>> SearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<PagedResult<KanjiSummaryDto>> SearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<PagedResult<GrammarPointSummaryDto>> SearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default);
}

public sealed class SearchVocabulariesByFilterHandler(IDictionaryReadRepository repository)
{
    public Task<PagedResult<VocabularySummaryDto>> HandleSearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchVocabulariesByFilterAsync(query, cancellationToken);
}

public sealed class SearchKanjiByFilterHandler(IDictionaryReadRepository repository)
{
    public Task<PagedResult<KanjiSummaryDto>> HandleSearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchKanjiByFilterAsync(query, cancellationToken);
}

public sealed class SearchGrammarPointsByFilterHandler(IDictionaryReadRepository repository)
{
    public Task<PagedResult<GrammarPointSummaryDto>> HandleSearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchGrammarPointsByFilterAsync(query, cancellationToken);
}

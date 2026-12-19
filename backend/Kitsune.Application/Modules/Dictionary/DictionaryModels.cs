using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Dictionary;

public sealed record LanguageDto(
    int Id,
    string LanguageCode,
    string LanguageName,
    string? IconUrl,
    bool IsActive);

public sealed record RadicalDto(
    int Id,
    string RadicalCharacter,
    string RadicalName,
    string? EnglishName,
    string? Description,
    int KanjiCount = 0);

public sealed record KanjiComponentChipDto(
    int KanjiId,
    string Character,
    string AmHanViet,
    string Meaning,
    int Order);

public sealed record VocabularySummaryDto(
    int Id,
    string Word,
    string? Pronunciation,
    string Meaning,
    string? FolderName,
    string? LanguageCode,
    int FolderId = 0,
    int LanguageId = 0,
    bool IsPinned = false,
    string? SpecificDataJson = null,
    IReadOnlyList<KanjiComponentChipDto>? KanjiComponents = null);

public sealed record VocabularyDetailDto(
    int Id,
    int FolderId,
    string? FolderName,
    int LanguageId,
    string? LanguageCode,
    string Word,
    string? Pronunciation,
    string Meaning,
    string? SpecificDataJson,
    DateTime CreatedAt,
    bool IsPinned,
    bool IsInSrs,
    IReadOnlyList<KanjiComponentChipDto> KanjiComponents);

public sealed record VocabularyFolderDto(
    int Id,
    int UserId,
    string FolderName,
    string? Description,
    bool IsPublic,
    int VocabularyCount,
    DateTime CreatedAt);

public sealed record KanjiSummaryDto(
    int Id,
    string Character,
    string? Onyomi,
    string? Kunyomi,
    string AmHanViet,
    string Meaning,
    int StrokeCount,
    int? JlptLevel,
    string? RadicalCharacter,
    int? RadicalId = null,
    string? Mnemonic = null,
    bool IsBookmarked = false);

public sealed record KanjiStructureLinkDto(
    int KanjiId,
    string Character,
    string AmHanViet,
    string Meaning,
    int Sequence);

public sealed record KanjiDetailDto(
    int Id,
    int? RadicalId,
    string? RadicalCharacter,
    string? RadicalName,
    string Character,
    string? Onyomi,
    string? Kunyomi,
    string AmHanViet,
    string Meaning,
    int StrokeCount,
    int? JlptLevel,
    string? Mnemonic,
    bool IsBookmarked,
    IReadOnlyList<KanjiStructureLinkDto> ChildComponents,
    IReadOnlyList<KanjiStructureLinkDto> ParentCompounds);

public sealed record GrammarExampleDto(
    long Id,
    string JapaneseText,
    string? Reading,
    string? MeaningVi,
    int OrderIndex);

public sealed record GrammarPointSummaryDto(
    long Id,
    string Title,
    string Meaning,
    string? Structure,
    int? JlptLevel,
    int ExampleCount,
    string? Explanation = null,
    bool IsDeleted = false,
    IReadOnlyList<GrammarExampleDto>? Examples = null);

public sealed record BookmarkToggleResultDto(bool IsBookmarked);
public sealed record SrsCardMembershipDto(bool IsInSrs, int? CardId, int? BoxLevel);

public sealed record SearchVocabulariesByFilterQuery(
    string? Keyword,
    int? LanguageId,
    PagedRequest Pagination,
    int? FolderId = null,
    int? CurrentUserId = null);

public sealed record SearchKanjiByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    PagedRequest Pagination,
    int? RadicalId = null,
    int? CurrentUserId = null);

public sealed record SearchGrammarPointsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    PagedRequest Pagination,
    bool IncludeDeleted = false);

public sealed record CreateRadicalCommand(
    string RadicalCharacter,
    string RadicalName,
    string? EnglishName,
    string? Description);

public sealed record UpdateRadicalCommand(
    string? RadicalCharacter,
    string? RadicalName,
    string? EnglishName,
    string? Description);

public sealed record CreateVocabularyFolderCommand(
    string FolderName,
    string? Description,
    bool IsPublic = false);

public sealed record UpdateVocabularyFolderCommand(
    string? FolderName,
    string? Description,
    bool? IsPublic);

public sealed record CopyItemToFolderCommand(
    FolderItemCopyKind ItemKind,
    string Word,
    string? Pronunciation,
    string Meaning,
    int? LanguageId = null,
    int? SourceVocabularyId = null,
    int? SourceKanjiId = null,
    IReadOnlyList<int>? KanjiIds = null,
    string? ExtraSpecificDataJson = null);

public sealed record CreateVocabularyCommand(
    int FolderId,
    int LanguageId,
    string Word,
    string? Pronunciation,
    string Meaning,
    string? SpecificDataJson = null,
    IReadOnlyList<int>? KanjiIds = null);

public sealed record UpdateVocabularyCommand(
    int? FolderId,
    int? LanguageId,
    string? Word,
    string? Pronunciation,
    string? Meaning,
    string? SpecificDataJson = null,
    IReadOnlyList<int>? KanjiIds = null);

public sealed record CreateKanjiCommand(
    string Character,
    string AmHanViet,
    string Meaning,
    int StrokeCount,
    int? RadicalId = null,
    string? Onyomi = null,
    string? Kunyomi = null,
    int? JlptLevel = null,
    string? Mnemonic = null);

public sealed record UpdateKanjiCommand(
    string? Character,
    string? AmHanViet,
    string? Meaning,
    int? StrokeCount,
    int? RadicalId,
    string? Onyomi,
    string? Kunyomi,
    int? JlptLevel,
    string? Mnemonic);

public sealed record GrammarExampleInput(
    string JapaneseText,
    string? Reading,
    string? MeaningVi,
    int OrderIndex);

public sealed record CreateGrammarPointCommand(
    string Title,
    string Meaning,
    string? Structure,
    int? JlptLevel,
    string? Explanation,
    IReadOnlyList<GrammarExampleInput>? Examples = null);

public sealed record UpdateGrammarPointCommand(
    string? Title,
    string? Meaning,
    string? Structure,
    int? JlptLevel,
    string? Explanation,
    IReadOnlyList<GrammarExampleInput>? Examples = null);

using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Common;

namespace Kitsune.Application.Modules.Dictionary;

public interface IDictionaryReadRepository
{
    Task<IReadOnlyList<LanguageDto>> GetAllLanguagesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RadicalDto>> GetAllRadicalsAsync(string? keyword = null, CancellationToken cancellationToken = default);

    Task<PagedResult<VocabularySummaryDto>> SearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VocabularySummaryDto>> SearchGlobalVocabulariesRankedAsync(
        string keyword,
        int limit,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<VocabularySummaryDto>> GetRandomVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default);

    Task<VocabularyDetailDto?> GetVocabularyByIdAsync(
        int vocabularyId,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<bool> IsVocabularyBookmarkedAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default);

    Task<SrsCardMembershipDto> GetVocabularySrsStatusAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<KanjiSummaryDto>> SearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KanjiSummaryDto>> GetRandomKanjiAsync(
        int limit,
        CancellationToken cancellationToken = default);

    Task<KanjiDetailDto?> GetKanjiByIdAsync(
        int kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<KanjiDetailDto?> GetKanjiByCharacterAsync(
        string character,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<GrammarPointSummaryDto>> SearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<GrammarPointSummaryDto?> GetGrammarPointByIdAsync(
        long grammarId,
        CancellationToken cancellationToken = default);
}

public interface IDictionaryWriteRepository
{
    Task<RadicalDto> CreateRadicalAsync(CreateRadicalCommand command, CancellationToken cancellationToken = default);
    Task<RadicalDto?> UpdateRadicalAsync(int radicalId, UpdateRadicalCommand command, CancellationToken cancellationToken = default);
    Task<bool> DeleteRadicalAsync(int radicalId, CancellationToken cancellationToken = default);

    Task<VocabularyDetailDto> CreateVocabularyWithKanjiSyncAsync(
        CreateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<VocabularyDetailDto?> UpdateVocabularyWithKanjiSyncAsync(
        int vocabularyId,
        UpdateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteVocabularyAsync(int vocabularyId, CancellationToken cancellationToken = default);
    Task<bool> ToggleVocabularyBookmarkAsync(int userId, int vocabularyId, CancellationToken cancellationToken = default);
    Task<SrsCardMembershipDto> AddVocabularyToSrsAsync(int userId, int vocabularyId, CancellationToken cancellationToken = default);

    Task<KanjiDetailDto> CreateKanjiAsync(CreateKanjiCommand command, CancellationToken cancellationToken = default);
    Task<KanjiDetailDto?> UpdateKanjiAsync(int kanjiId, UpdateKanjiCommand command, CancellationToken cancellationToken = default);
    Task<bool> DeleteKanjiAsync(int kanjiId, CancellationToken cancellationToken = default);
    Task<bool> ToggleKanjiBookmarkAsync(int userId, int kanjiId, CancellationToken cancellationToken = default);

    Task<GrammarPointSummaryDto> CreateGrammarPointWithExamplesAsync(
        CreateGrammarPointCommand command,
        CancellationToken cancellationToken = default);

    Task<GrammarPointSummaryDto?> UpdateGrammarPointWithExamplesAsync(
        long grammarId,
        UpdateGrammarPointCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SoftDeleteGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default);
    Task<bool> RestoreGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default);
}

public interface IVocabularyFolderRepository
{
    Task<IReadOnlyList<VocabularyFolderDto>> GetFoldersByFilterAsync(
        int? ownerUserId,
        bool includePublic,
        CancellationToken cancellationToken = default);

    Task<VocabularyFolderDto?> GetFolderByIdAsync(int folderId, CancellationToken cancellationToken = default);

    Task<VocabularyFolderDto> CreateFolderAsync(
        int ownerUserId,
        CreateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default);

    Task<VocabularyFolderDto?> UpdateFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        UpdateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<Result> MoveVocabularyToFolderAsync(
        int folderId,
        int vocabularyId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);

    Task<Result<VocabularyDetailDto>> CopyItemToFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CopyItemToFolderCommand command,
        CancellationToken cancellationToken = default);
}

public sealed class DictionaryApplicationService(
    IDictionaryReadRepository readRepository,
    IDictionaryWriteRepository writeRepository,
    IVocabularyFolderRepository folderRepository)
{
    public Task<IReadOnlyList<LanguageDto>> GetAllLanguagesAsync(CancellationToken cancellationToken = default) =>
        readRepository.GetAllLanguagesAsync(cancellationToken);

    public Task<IReadOnlyList<RadicalDto>> GetAllRadicalsAsync(string? keyword, CancellationToken cancellationToken = default) =>
        readRepository.GetAllRadicalsAsync(keyword, cancellationToken);

    public async Task<Result<RadicalDto>> CreateRadicalAsync(
        CreateRadicalCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.RadicalCharacter) || string.IsNullOrWhiteSpace(command.RadicalName))
        {
            return Result.Failure<RadicalDto>(new Error("Validation.Radical", "Radical character and name are required."));
        }

        return Result.Success(await writeRepository.CreateRadicalAsync(command, cancellationToken));
    }

    public async Task<Result<RadicalDto>> UpdateRadicalAsync(
        int radicalId,
        UpdateRadicalCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateRadicalAsync(radicalId, command, cancellationToken);
        return updated is null
            ? Result.Failure<RadicalDto>(new Error("Dictionary.NotFound", "Radical was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> DeleteRadicalAsync(int radicalId, CancellationToken cancellationToken = default) =>
        await writeRepository.DeleteRadicalAsync(radicalId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Radical was not found."));

    public Task<IReadOnlyList<VocabularyFolderDto>> GetVocabularyFoldersAsync(
        int? ownerUserId,
        bool includePublic,
        CancellationToken cancellationToken = default) =>
        folderRepository.GetFoldersByFilterAsync(ownerUserId, includePublic, cancellationToken);

    public async Task<Result<VocabularyFolderDto>> GetVocabularyFolderByIdAsync(
        int folderId,
        CancellationToken cancellationToken = default)
    {
        var folder = await folderRepository.GetFolderByIdAsync(folderId, cancellationToken);
        return folder is null
            ? Result.Failure<VocabularyFolderDto>(new Error("Dictionary.NotFound", "Vocabulary folder was not found."))
            : Result.Success(folder);
    }

    public async Task<Result<VocabularyFolderDto>> CreateVocabularyFolderAsync(
        int ownerUserId,
        CreateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.FolderName))
        {
            return Result.Failure<VocabularyFolderDto>(new Error("Validation.Folder", "Folder name is required."));
        }

        return Result.Success(await folderRepository.CreateFolderAsync(ownerUserId, command, cancellationToken));
    }

    public async Task<Result<VocabularyFolderDto>> UpdateVocabularyFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        UpdateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await folderRepository.UpdateFolderAsync(folderId, requesterUserId, isAdmin, command, cancellationToken);
        return updated is null
            ? Result.Failure<VocabularyFolderDto>(new Error("Dictionary.NotFound", "Folder was not found or access denied."))
            : Result.Success(updated);
    }

    public async Task<Result> DeleteVocabularyFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default) =>
        await folderRepository.DeleteFolderAsync(folderId, requesterUserId, isAdmin, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Folder was not found or access denied."));

    public Task<Result> MoveVocabularyToFolderAsync(
        int folderId,
        int vocabularyId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default) =>
        folderRepository.MoveVocabularyToFolderAsync(folderId, vocabularyId, requesterUserId, isAdmin, cancellationToken);

    public async Task<Result<VocabularyDetailDto>> CopyItemToVocabularyFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CopyItemToFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Word) || string.IsNullOrWhiteSpace(command.Meaning))
        {
            return Result.Failure<VocabularyDetailDto>(
                new Error("Validation.FolderItem", "Word and meaning are required to save an item into a folder."));
        }

        return await folderRepository.CopyItemToFolderAsync(folderId, requesterUserId, isAdmin, command, cancellationToken);
    }

    public Task<PagedResult<VocabularySummaryDto>> SearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchVocabulariesByFilterAsync(query, cancellationToken);

    public Task<IReadOnlyList<VocabularySummaryDto>> SearchGlobalVocabulariesRankedAsync(
        string? keyword,
        int limit,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var trimmed = keyword?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return Task.FromResult<IReadOnlyList<VocabularySummaryDto>>([]);
        }

        return readRepository.SearchGlobalVocabulariesRankedAsync(trimmed, Math.Clamp(limit, 1, 50), currentUserId, cancellationToken);
    }

    public Task<IReadOnlyList<VocabularySummaryDto>> GetRandomVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetRandomVocabulariesAsync(Math.Clamp(limit, 1, 50), cancellationToken);

    public async Task<Result<VocabularyDetailDto>> GetVocabularyByIdAsync(
        int vocabularyId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var item = await readRepository.GetVocabularyByIdAsync(vocabularyId, currentUserId, cancellationToken);
        return item is null
            ? Result.Failure<VocabularyDetailDto>(new Error("Dictionary.NotFound", "Vocabulary was not found."))
            : Result.Success(item);
    }

    public async Task<Result<VocabularyDetailDto>> CreateVocabularyAsync(
        CreateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Word) || string.IsNullOrWhiteSpace(command.Meaning))
        {
            return Result.Failure<VocabularyDetailDto>(
                new Error("Validation.Vocabulary", "Word and meaning are required."));
        }

        return Result.Success(await writeRepository.CreateVocabularyWithKanjiSyncAsync(command, currentUserId, cancellationToken));
    }

    public async Task<Result<VocabularyDetailDto>> UpdateVocabularyAsync(
        int vocabularyId,
        UpdateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateVocabularyWithKanjiSyncAsync(vocabularyId, command, currentUserId, cancellationToken);
        return updated is null
            ? Result.Failure<VocabularyDetailDto>(new Error("Dictionary.NotFound", "Vocabulary was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> DeleteVocabularyAsync(int vocabularyId, CancellationToken cancellationToken = default) =>
        await writeRepository.DeleteVocabularyAsync(vocabularyId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Vocabulary was not found."));

    public async Task<BookmarkToggleResultDto> GetVocabularyBookmarkStatusAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default) =>
        new(await readRepository.IsVocabularyBookmarkedAsync(userId, vocabularyId, cancellationToken));

    public async Task<BookmarkToggleResultDto> ToggleVocabularyBookmarkAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default) =>
        new(await writeRepository.ToggleVocabularyBookmarkAsync(userId, vocabularyId, cancellationToken));

    public Task<SrsCardMembershipDto> GetVocabularySrsStatusAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetVocabularySrsStatusAsync(userId, vocabularyId, cancellationToken);

    public Task<SrsCardMembershipDto> AddVocabularyToSrsAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default) =>
        writeRepository.AddVocabularyToSrsAsync(userId, vocabularyId, cancellationToken);

    public Task<PagedResult<KanjiSummaryDto>> SearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchKanjiByFilterAsync(query, cancellationToken);

    public Task<IReadOnlyList<KanjiSummaryDto>> GetRandomKanjiAsync(
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetRandomKanjiAsync(Math.Clamp(limit, 1, 60), cancellationToken);

    public async Task<Result<KanjiDetailDto>> GetKanjiByIdAsync(
        int kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var item = await readRepository.GetKanjiByIdAsync(kanjiId, currentUserId, cancellationToken);
        return item is null
            ? Result.Failure<KanjiDetailDto>(new Error("Dictionary.NotFound", "Kanji was not found."))
            : Result.Success(item);
    }

    public async Task<Result<KanjiDetailDto>> GetKanjiByCharacterAsync(
        string character,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var item = await readRepository.GetKanjiByCharacterAsync(character.Trim(), currentUserId, cancellationToken);
        return item is null
            ? Result.Failure<KanjiDetailDto>(new Error("Dictionary.NotFound", "Kanji character was not found."))
            : Result.Success(item);
    }

    public async Task<Result<KanjiDetailDto>> CreateKanjiAsync(
        CreateKanjiCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Character) ||
            string.IsNullOrWhiteSpace(command.AmHanViet) ||
            string.IsNullOrWhiteSpace(command.Meaning))
        {
            return Result.Failure<KanjiDetailDto>(
                new Error("Validation.Kanji", "Character, Sino-Vietnamese reading, and meaning are required."));
        }

        return Result.Success(await writeRepository.CreateKanjiAsync(command, cancellationToken));
    }

    public async Task<Result<KanjiDetailDto>> UpdateKanjiAsync(
        int kanjiId,
        UpdateKanjiCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateKanjiAsync(kanjiId, command, cancellationToken);
        return updated is null
            ? Result.Failure<KanjiDetailDto>(new Error("Dictionary.NotFound", "Kanji was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> DeleteKanjiAsync(int kanjiId, CancellationToken cancellationToken = default) =>
        await writeRepository.DeleteKanjiAsync(kanjiId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Kanji was not found."));

    public async Task<BookmarkToggleResultDto> ToggleKanjiBookmarkAsync(
        int userId,
        int kanjiId,
        CancellationToken cancellationToken = default) =>
        new(await writeRepository.ToggleKanjiBookmarkAsync(userId, kanjiId, cancellationToken));

    public Task<PagedResult<GrammarPointSummaryDto>> SearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchGrammarPointsByFilterAsync(query, cancellationToken);

    public async Task<Result<GrammarPointSummaryDto>> GetGrammarPointByIdAsync(
        long grammarId,
        CancellationToken cancellationToken = default)
    {
        var item = await readRepository.GetGrammarPointByIdAsync(grammarId, cancellationToken);
        return item is null
            ? Result.Failure<GrammarPointSummaryDto>(new Error("Dictionary.NotFound", "Grammar point was not found."))
            : Result.Success(item);
    }

    public async Task<Result<GrammarPointSummaryDto>> CreateGrammarPointAsync(
        CreateGrammarPointCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Meaning))
        {
            return Result.Failure<GrammarPointSummaryDto>(
                new Error("Validation.Grammar", "Grammar title and meaning are required."));
        }

        return Result.Success(await writeRepository.CreateGrammarPointWithExamplesAsync(command, cancellationToken));
    }

    public async Task<Result<GrammarPointSummaryDto>> UpdateGrammarPointAsync(
        long grammarId,
        UpdateGrammarPointCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateGrammarPointWithExamplesAsync(grammarId, command, cancellationToken);
        return updated is null
            ? Result.Failure<GrammarPointSummaryDto>(new Error("Dictionary.NotFound", "Grammar point was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> SoftDeleteGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default) =>
        await writeRepository.SoftDeleteGrammarPointAsync(grammarId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Grammar point was not found."));

    public async Task<Result> RestoreGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default) =>
        await writeRepository.RestoreGrammarPointAsync(grammarId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Grammar point was not found."));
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

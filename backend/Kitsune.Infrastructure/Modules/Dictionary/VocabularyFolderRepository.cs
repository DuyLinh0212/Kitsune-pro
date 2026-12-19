using System.Text.Json;
using System.Text.Json.Nodes;
using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Domain.Common;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Dictionary;

public sealed class VocabularyFolderRepository(
    IDatabaseConnectionFactory connectionFactory,
    IDictionaryReadRepository dictionaryReadRepository) : IVocabularyFolderRepository
{
    public async Task<IReadOnlyList<VocabularyFolderDto>> GetFoldersByFilterAsync(
        int? ownerUserId,
        bool includePublic,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                f."Id", f."UserId", f."FolderName", f."Description", f."IsPublic",
                (SELECT COUNT(*)::int FROM public."Vocabularies" v WHERE v."FolderId" = f."Id"),
                f."CreatedAt"
            FROM public."VocabularyFolder" f
            WHERE (@ownerUserId IS NULL AND (@includePublic = TRUE OR f."IsPublic" = TRUE))
               OR (@ownerUserId IS NOT NULL AND (f."UserId" = @ownerUserId OR (@includePublic = TRUE AND f."IsPublic" = TRUE)))
            ORDER BY f."CreatedAt" DESC, f."Id" DESC;
            """, connection);
        command
            .WithNullableInt("ownerUserId", ownerUserId)
            .WithNullableBool("includePublic", includePublic);

        var folders = new List<VocabularyFolderDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            folders.Add(MapFolder(reader));
        }

        return folders;
    }

    public async Task<VocabularyFolderDto?> GetFolderByIdAsync(
        int folderId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                f."Id", f."UserId", f."FolderName", f."Description", f."IsPublic",
                (SELECT COUNT(*)::int FROM public."Vocabularies" v WHERE v."FolderId" = f."Id"),
                f."CreatedAt"
            FROM public."VocabularyFolder" f
            WHERE f."Id" = @folderId;
            """, connection);
        command.WithNullableInt("folderId", folderId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapFolder(reader) : null;
    }

    public async Task<VocabularyFolderDto> CreateFolderAsync(
        int ownerUserId,
        CreateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."VocabularyFolder" ("UserId", "FolderName", "Description", "IsPublic")
            VALUES (@userId, @folderName, @description, @isPublic)
            RETURNING "Id", "UserId", "FolderName", "Description", "IsPublic", 0, "CreatedAt";
            """, connection);
        insertCmd
            .WithNullableInt("userId", ownerUserId)
            .WithNullableText("folderName", command.FolderName.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableBool("isPublic", command.IsPublic);

        await using var reader = await insertCmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return MapFolder(reader);
    }

    public async Task<VocabularyFolderDto?> UpdateFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        UpdateVocabularyFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var updateCmd = new NpgsqlCommand("""
            UPDATE public."VocabularyFolder"
            SET "FolderName" = COALESCE(@folderName, "FolderName"),
                "Description" = COALESCE(@description, "Description"),
                "IsPublic" = COALESCE(@isPublic, "IsPublic")
            WHERE "Id" = @folderId AND (@isAdmin = TRUE OR "UserId" = @userId);
            """, connection);
        updateCmd
            .WithNullableInt("folderId", folderId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableInt("userId", requesterUserId)
            .WithNullableText("folderName", command.FolderName?.Trim())
            .WithNullableText("description", command.Description?.Trim())
            .WithNullableBool("isPublic", command.IsPublic);

        return await updateCmd.ExecuteNonQueryAsync(cancellationToken) > 0
            ? await GetFolderByIdAsync(folderId, cancellationToken)
            : null;
    }

    public async Task<bool> DeleteFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        if (!await CanModifyFolderAsync(connection, folderId, requesterUserId, isAdmin, cancellationToken))
        {
            return false;
        }

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var deleteCardsCmd = new NpgsqlCommand("""
            DELETE FROM public."SRSCards"
            WHERE "VocabularyId" IN (
                SELECT "Id" FROM public."Vocabularies" WHERE "FolderId" = @folderId
            );
            """, connection, transaction))
        {
            deleteCardsCmd.WithNullableInt("folderId", folderId);
            await deleteCardsCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        int deleted;
        await using (var deleteCmd = new NpgsqlCommand("""
            DELETE FROM public."VocabularyFolder"
            WHERE "Id" = @folderId AND (@isAdmin = TRUE OR "UserId" = @userId);
            """, connection, transaction))
        {
            deleteCmd
                .WithNullableInt("folderId", folderId)
                .WithNullableBool("isAdmin", isAdmin)
                .WithNullableInt("userId", requesterUserId);
            deleted = await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    public async Task<Result> MoveVocabularyToFolderAsync(
        int folderId,
        int vocabularyId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        if (!await CanModifyFolderAsync(connection, folderId, requesterUserId, isAdmin, cancellationToken))
        {
            return Result.Failure(new Error("Dictionary.Forbidden", "Target folder was not found or access was denied."));
        }

        await using var updateCmd = new NpgsqlCommand("""
            UPDATE public."Vocabularies"
            SET "FolderId" = @folderId
            WHERE "Id" = @vocabularyId;
            """, connection);
        updateCmd.WithNullableInt("folderId", folderId).WithNullableInt("vocabularyId", vocabularyId);

        return await updateCmd.ExecuteNonQueryAsync(cancellationToken) > 0
            ? Result.Success()
            : Result.Failure(new Error("Dictionary.NotFound", "Vocabulary was not found."));
    }

    public async Task<Result<VocabularyDetailDto>> CopyItemToFolderAsync(
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CopyItemToFolderCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        if (!await CanModifyFolderAsync(connection, folderId, requesterUserId, isAdmin, cancellationToken))
        {
            return Result.Failure<VocabularyDetailDto>(
                new Error("Dictionary.Forbidden", "Target folder was not found or access was denied."));
        }

        var itemTypeTag = command.ItemKind == FolderItemCopyKind.Kanji ? "kanji" : "vocabulary";
        var normalizedWord = command.Word.Trim();

        if (await ExistsDuplicateInFolderAsync(connection, folderId, normalizedWord, itemTypeTag, cancellationToken))
        {
            return Result.Failure<VocabularyDetailDto>(
                new Error("Dictionary.Duplicate", $"'{normalizedWord}' already exists in this folder."));
        }

        var languageId = command.LanguageId ?? await ResolveJapaneseLanguageIdAsync(connection, cancellationToken);
        var mergedSpecificData = BuildMergedSpecificDataJson(command, itemTypeTag);
        var explicitKanjiIds = ResolveExplicitKanjiIds(command);

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        int createdVocabId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Vocabularies" ("FolderId", "LanguageId", "Word", "Pronunciation", "Meaning", "SpecificData")
            VALUES (@folderId, @languageId, @word, @pronunciation, @meaning, @specificData)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableInt("folderId", folderId)
                .WithNullableInt("languageId", languageId)
                .WithNullableText("word", normalizedWord)
                .WithNullableText("pronunciation", command.Pronunciation?.Trim())
                .WithNullableText("meaning", command.Meaning.Trim())
                .WithNullableJsonb("specificData", mergedSpecificData);

            createdVocabId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        await DictionaryWriteRepository.SyncKanjiComponentsInTransactionAsync(
            connection,
            transaction,
            createdVocabId,
            normalizedWord,
            explicitKanjiIds,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        var detail = await dictionaryReadRepository.GetVocabularyByIdAsync(createdVocabId, requesterUserId, cancellationToken);
        return Result.Success(detail!);
    }

    private static async Task<bool> CanModifyFolderAsync(
        NpgsqlConnection connection,
        int folderId,
        int requesterUserId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT EXISTS(
                SELECT 1 FROM public."VocabularyFolder"
                WHERE "Id" = @folderId AND (@isAdmin = TRUE OR "UserId" = @userId)
            );
            """, connection);
        cmd
            .WithNullableInt("folderId", folderId)
            .WithNullableBool("isAdmin", isAdmin)
            .WithNullableInt("userId", requesterUserId);
        return Convert.ToBoolean(await cmd.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<bool> ExistsDuplicateInFolderAsync(
        NpgsqlConnection connection,
        int folderId,
        string word,
        string itemTypeTag,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT EXISTS(
                SELECT 1 FROM public."Vocabularies"
                WHERE "FolderId" = @folderId
                  AND LOWER("Word") = LOWER(@word)
                  AND COALESCE("SpecificData"->>'_kitsuneItemType', 'vocabulary') = @itemTypeTag
            );
            """, connection);
        cmd
            .WithNullableInt("folderId", folderId)
            .WithNullableText("word", word)
            .WithNullableText("itemTypeTag", itemTypeTag);
        return Convert.ToBoolean(await cmd.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<int> ResolveJapaneseLanguageIdAsync(
        NpgsqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand("""
            SELECT "Id" FROM public."Languages"
            ORDER BY CASE WHEN LOWER("LanguageCode") IN ('ja', 'jp') THEN 0 ELSE 1 END, "Id" ASC
            LIMIT 1;
            """, connection);
        var result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 1 : Convert.ToInt32(result);
    }

    private static string BuildMergedSpecificDataJson(CopyItemToFolderCommand command, string itemTypeTag)
    {
        JsonObject root;
        try
        {
            root = !string.IsNullOrWhiteSpace(command.ExtraSpecificDataJson)
                ? JsonNode.Parse(command.ExtraSpecificDataJson) as JsonObject ?? new JsonObject()
                : new JsonObject();
        }
        catch (JsonException)
        {
            root = new JsonObject();
        }

        root["_kitsuneItemType"] = itemTypeTag;
        if (command.SourceVocabularyId.HasValue)
        {
            root["_sourceVocabularyId"] = command.SourceVocabularyId.Value;
        }

        if (command.SourceKanjiId.HasValue)
        {
            root["_sourceKanjiId"] = command.SourceKanjiId.Value;
        }

        return root.ToJsonString();
    }

    private static IReadOnlyList<int>? ResolveExplicitKanjiIds(CopyItemToFolderCommand command)
    {
        if (command.KanjiIds is { Count: > 0 })
        {
            return command.KanjiIds;
        }

        return command.SourceKanjiId.HasValue ? [command.SourceKanjiId.Value] : null;
    }

    private static VocabularyFolderDto MapFolder(NpgsqlDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetInt32(1),
        reader.GetString(2),
        reader.GetNullableString(3),
        reader.GetBoolean(4),
        reader.GetInt32(5),
        reader.GetDateTime(6));
}

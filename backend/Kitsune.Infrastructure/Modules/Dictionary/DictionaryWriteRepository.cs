using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Domain.Modules.Dictionary;
using Kitsune.Domain.Modules.Learning;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Dictionary;

public sealed class DictionaryWriteRepository(
    IDatabaseConnectionFactory connectionFactory,
    IDictionaryReadRepository readRepository) : IDictionaryWriteRepository
{
    public async Task<RadicalDto> CreateRadicalAsync(
        CreateRadicalCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."Radical" ("RadicalCharacter", "RadicalName", "EnglishName", "Description")
            VALUES (@character, @name, @englishName, @description)
            RETURNING "Id", "RadicalCharacter", "RadicalName", "EnglishName", "Description";
            """, connection);
        cmd
            .WithNullableText("character", command.RadicalCharacter.Trim())
            .WithNullableText("name", command.RadicalName.Trim())
            .WithNullableText("englishName", command.EnglishName?.Trim())
            .WithNullableText("description", command.Description?.Trim());

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return new RadicalDto(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetNullableString(3),
            reader.GetNullableString(4),
            0);
    }

    public async Task<RadicalDto?> UpdateRadicalAsync(
        int radicalId,
        UpdateRadicalCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Radical"
            SET "RadicalCharacter" = COALESCE(@character, "RadicalCharacter"),
                "RadicalName" = COALESCE(@name, "RadicalName"),
                "EnglishName" = COALESCE(@englishName, "EnglishName"),
                "Description" = COALESCE(@description, "Description")
            WHERE "Id" = @radicalId
            RETURNING "Id", "RadicalCharacter", "RadicalName", "EnglishName", "Description";
            """, connection);
        cmd
            .WithNullableInt("radicalId", radicalId)
            .WithNullableText("character", command.RadicalCharacter?.Trim())
            .WithNullableText("name", command.RadicalName?.Trim())
            .WithNullableText("englishName", command.EnglishName?.Trim())
            .WithNullableText("description", command.Description?.Trim());

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new RadicalDto(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetNullableString(3),
            reader.GetNullableString(4));
    }

    public async Task<bool> DeleteRadicalAsync(int radicalId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand(
            """DELETE FROM public."Radical" WHERE "Id" = @radicalId;""",
            connection);
        cmd.WithNullableInt("radicalId", radicalId);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<VocabularyDetailDto> CreateVocabularyWithKanjiSyncAsync(
        CreateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int newId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."Vocabularies" ("FolderId", "LanguageId", "Word", "Pronunciation", "Meaning", "SpecificData")
            VALUES (@folderId, @languageId, @word, @pronunciation, @meaning, @specificData)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableInt("folderId", command.FolderId)
                .WithNullableInt("languageId", command.LanguageId)
                .WithNullableText("word", command.Word.Trim())
                .WithNullableText("pronunciation", command.Pronunciation?.Trim())
                .WithNullableText("meaning", command.Meaning.Trim())
                .WithNullableJsonb("specificData", command.SpecificDataJson);

            newId = Convert.ToInt32(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        await SyncKanjiComponentsInTransactionAsync(
            connection,
            transaction,
            newId,
            command.Word.Trim(),
            command.KanjiIds,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return (await readRepository.GetVocabularyByIdAsync(newId, currentUserId, cancellationToken))!;
    }

    public async Task<VocabularyDetailDto?> UpdateVocabularyWithKanjiSyncAsync(
        int vocabularyId,
        UpdateVocabularyCommand command,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        string? resultingWord;
        await using (var updateCmd = new NpgsqlCommand("""
            UPDATE public."Vocabularies"
            SET "FolderId" = COALESCE(@folderId, "FolderId"),
                "LanguageId" = COALESCE(@languageId, "LanguageId"),
                "Word" = COALESCE(@word, "Word"),
                "Pronunciation" = COALESCE(@pronunciation, "Pronunciation"),
                "Meaning" = COALESCE(@meaning, "Meaning"),
                "SpecificData" = COALESCE(@specificData, "SpecificData")
            WHERE "Id" = @vocabularyId
            RETURNING "Word";
            """, connection, transaction))
        {
            updateCmd
                .WithNullableInt("vocabularyId", vocabularyId)
                .WithNullableInt("folderId", command.FolderId)
                .WithNullableInt("languageId", command.LanguageId)
                .WithNullableText("word", command.Word?.Trim())
                .WithNullableText("pronunciation", command.Pronunciation?.Trim())
                .WithNullableText("meaning", command.Meaning?.Trim())
                .WithNullableJsonb("specificData", command.SpecificDataJson);

            resultingWord = await updateCmd.ExecuteScalarAsync(cancellationToken) as string;
        }

        if (resultingWord is null)
        {
            return null;
        }

        if (command.Word is not null || command.KanjiIds is not null)
        {
            await SyncKanjiComponentsInTransactionAsync(
                connection,
                transaction,
                vocabularyId,
                resultingWord,
                command.KanjiIds,
                cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await readRepository.GetVocabularyByIdAsync(vocabularyId, currentUserId, cancellationToken);
    }

    public async Task<bool> DeleteVocabularyAsync(int vocabularyId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var deleteCardsCmd = new NpgsqlCommand(
            """DELETE FROM public."SRSCards" WHERE "VocabularyId" = @vocabularyId;""",
            connection,
            transaction))
        {
            deleteCardsCmd.WithNullableInt("vocabularyId", vocabularyId);
            await deleteCardsCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        int deleted;
        await using (var cmd = new NpgsqlCommand(
            """DELETE FROM public."Vocabularies" WHERE "Id" = @vocabularyId;""",
            connection,
            transaction))
        {
            cmd.WithNullableInt("vocabularyId", vocabularyId);
            deleted = await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    public async Task<bool> ToggleVocabularyBookmarkAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var deleteCmd = new NpgsqlCommand("""
            DELETE FROM public."VocabularyBookmarks"
            WHERE "UserId" = @userId AND "VocabularyId" = @vocabularyId;
            """, connection);
        deleteCmd.WithNullableInt("userId", userId).WithNullableInt("vocabularyId", vocabularyId);

        if (await deleteCmd.ExecuteNonQueryAsync(cancellationToken) > 0)
        {
            return false;
        }

        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."VocabularyBookmarks" ("UserId", "VocabularyId", "IsPinned")
            VALUES (@userId, @vocabularyId, TRUE)
            ON CONFLICT ("UserId", "VocabularyId") DO UPDATE SET "IsPinned" = TRUE, "PinnedAt" = NOW();
            """, connection);
        insertCmd.WithNullableInt("userId", userId).WithNullableInt("vocabularyId", vocabularyId);
        await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        return true;
    }

    public async Task<SrsCardMembershipDto> AddVocabularyToSrsAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."SRSCards"
                ("UserId", "VocabularyId", "BoxLevel", "EaseFactor", "IntervalDays", "Repetitions", "NextReviewDate")
            VALUES (@userId, @vocabularyId, 1, @easeFactor, 1, 0, @nextReview)
            ON CONFLICT ("UserId", "VocabularyId") DO UPDATE
                SET "BoxLevel" = GREATEST(public."SRSCards"."BoxLevel", 1)
            RETURNING "Id", "BoxLevel";
            """, connection);
        cmd
            .WithNullableInt("userId", userId)
            .WithNullableInt("vocabularyId", vocabularyId)
            .WithNumeric("easeFactor", SrsScheduler.DefaultEaseFactor)
            .WithTimestampUtc("nextReview", DateTime.UtcNow.AddHours(1));

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return new SrsCardMembershipDto(true, reader.GetInt32(0), reader.GetInt32(1));
    }

    public async Task<KanjiDetailDto> CreateKanjiAsync(
        CreateKanjiCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            INSERT INTO public."Kanji"
                ("RadicalId", "Character", "Onyomi", "Kunyomi", "AmHanViet", "Meaning", "StrokeCount", "JlptLevel", "Mnemonic")
            VALUES (@radicalId, @character, @onyomi, @kunyomi, @amHanViet, @meaning, @strokeCount, @jlptLevel, @mnemonic)
            RETURNING "Id";
            """, connection);
        cmd
            .WithNullableInt("radicalId", command.RadicalId)
            .WithNullableText("character", command.Character.Trim())
            .WithNullableText("onyomi", command.Onyomi?.Trim())
            .WithNullableText("kunyomi", command.Kunyomi?.Trim())
            .WithNullableText("amHanViet", command.AmHanViet.Trim())
            .WithNullableText("meaning", command.Meaning.Trim())
            .WithNullableInt("strokeCount", command.StrokeCount)
            .WithNullableInt("jlptLevel", command.JlptLevel)
            .WithNullableText("mnemonic", command.Mnemonic?.Trim());

        var newId = Convert.ToInt32(await cmd.ExecuteScalarAsync(cancellationToken));
        return (await readRepository.GetKanjiByIdAsync(newId, null, cancellationToken))!;
    }

    public async Task<KanjiDetailDto?> UpdateKanjiAsync(
        int kanjiId,
        UpdateKanjiCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."Kanji"
            SET "RadicalId" = COALESCE(@radicalId, "RadicalId"),
                "Character" = COALESCE(@character, "Character"),
                "Onyomi" = COALESCE(@onyomi, "Onyomi"),
                "Kunyomi" = COALESCE(@kunyomi, "Kunyomi"),
                "AmHanViet" = COALESCE(@amHanViet, "AmHanViet"),
                "Meaning" = COALESCE(@meaning, "Meaning"),
                "StrokeCount" = COALESCE(@strokeCount, "StrokeCount"),
                "JlptLevel" = COALESCE(@jlptLevel, "JlptLevel"),
                "Mnemonic" = COALESCE(@mnemonic, "Mnemonic")
            WHERE "Id" = @kanjiId;
            """, connection);
        cmd
            .WithNullableInt("kanjiId", kanjiId)
            .WithNullableInt("radicalId", command.RadicalId)
            .WithNullableText("character", command.Character?.Trim())
            .WithNullableText("onyomi", command.Onyomi?.Trim())
            .WithNullableText("kunyomi", command.Kunyomi?.Trim())
            .WithNullableText("amHanViet", command.AmHanViet?.Trim())
            .WithNullableText("meaning", command.Meaning?.Trim())
            .WithNullableInt("strokeCount", command.StrokeCount)
            .WithNullableInt("jlptLevel", command.JlptLevel)
            .WithNullableText("mnemonic", command.Mnemonic?.Trim());

        var rows = await cmd.ExecuteNonQueryAsync(cancellationToken);
        return rows == 0 ? null : await readRepository.GetKanjiByIdAsync(kanjiId, null, cancellationToken);
    }

    public async Task<bool> DeleteKanjiAsync(int kanjiId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var cleanupCmd = new NpgsqlCommand("""
            DELETE FROM public."SRSCards" WHERE "KanjiId" = @kanjiId;
            DELETE FROM public."KanjiComponents" WHERE "KanjiId" = @kanjiId;
            DELETE FROM public."KanjiStructures" WHERE "ParentKanjiId" = @kanjiId OR "ChildKanjiId" = @kanjiId;
            """, connection, transaction))
        {
            cleanupCmd.WithNullableInt("kanjiId", kanjiId);
            await cleanupCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        int deleted;
        await using (var cmd = new NpgsqlCommand(
            """DELETE FROM public."Kanji" WHERE "Id" = @kanjiId;""",
            connection,
            transaction))
        {
            cmd.WithNullableInt("kanjiId", kanjiId);
            deleted = await cmd.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return deleted > 0;
    }

    public async Task<bool> ToggleKanjiBookmarkAsync(
        int userId,
        int kanjiId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var deleteCmd = new NpgsqlCommand("""
            DELETE FROM public."KanjiBookmarks"
            WHERE "UserId" = @userId AND "KanjiId" = @kanjiId;
            """, connection);
        deleteCmd.WithNullableInt("userId", userId).WithNullableInt("kanjiId", kanjiId);

        if (await deleteCmd.ExecuteNonQueryAsync(cancellationToken) > 0)
        {
            return false;
        }

        await using var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."KanjiBookmarks" ("UserId", "KanjiId")
            VALUES (@userId, @kanjiId)
            ON CONFLICT ("UserId", "KanjiId") DO NOTHING;
            """, connection);
        insertCmd.WithNullableInt("userId", userId).WithNullableInt("kanjiId", kanjiId);
        await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        return true;
    }

    public async Task<GrammarPointSummaryDto> CreateGrammarPointWithExamplesAsync(
        CreateGrammarPointCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        long grammarId;
        await using (var insertCmd = new NpgsqlCommand("""
            INSERT INTO public."GrammarPoints" ("Title", "Meaning", "Structure", "JlptLevel", "Explanation")
            VALUES (@title, @meaning, @structure, @jlptLevel, @explanation)
            RETURNING "Id";
            """, connection, transaction))
        {
            insertCmd
                .WithNullableText("title", command.Title.Trim())
                .WithNullableText("meaning", command.Meaning.Trim())
                .WithNullableText("structure", command.Structure?.Trim())
                .WithNullableInt("jlptLevel", command.JlptLevel)
                .WithNullableText("explanation", command.Explanation?.Trim());
            grammarId = Convert.ToInt64(await insertCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (command.Examples is { Count: > 0 })
        {
            await ReplaceGrammarExamplesInTransactionAsync(connection, transaction, grammarId, command.Examples, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return (await readRepository.GetGrammarPointByIdAsync(grammarId, cancellationToken))!;
    }

    public async Task<GrammarPointSummaryDto?> UpdateGrammarPointWithExamplesAsync(
        long grammarId,
        UpdateGrammarPointCommand command,
        CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var updateCmd = new NpgsqlCommand("""
            UPDATE public."GrammarPoints"
            SET "Title" = COALESCE(@title, "Title"),
                "Meaning" = COALESCE(@meaning, "Meaning"),
                "Structure" = COALESCE(@structure, "Structure"),
                "JlptLevel" = COALESCE(@jlptLevel, "JlptLevel"),
                "Explanation" = COALESCE(@explanation, "Explanation")
            WHERE "Id" = @grammarId;
            """, connection, transaction))
        {
            updateCmd
                .WithNullableBigInt("grammarId", grammarId)
                .WithNullableText("title", command.Title?.Trim())
                .WithNullableText("meaning", command.Meaning?.Trim())
                .WithNullableText("structure", command.Structure?.Trim())
                .WithNullableInt("jlptLevel", command.JlptLevel)
                .WithNullableText("explanation", command.Explanation?.Trim());

            if (await updateCmd.ExecuteNonQueryAsync(cancellationToken) == 0)
            {
                return null;
            }
        }

        if (command.Examples is not null)
        {
            await ReplaceGrammarExamplesInTransactionAsync(connection, transaction, grammarId, command.Examples, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return await readRepository.GetGrammarPointByIdAsync(grammarId, cancellationToken);
    }

    public async Task<bool> SoftDeleteGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."GrammarPoints"
            SET "IsDeleted" = TRUE, "DeletedAt" = NOW()
            WHERE "Id" = @grammarId AND "IsDeleted" = FALSE;
            """, connection);
        cmd.WithNullableBigInt("grammarId", grammarId);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task<bool> RestoreGrammarPointAsync(long grammarId, CancellationToken cancellationToken = default)
    {
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var cmd = new NpgsqlCommand("""
            UPDATE public."GrammarPoints"
            SET "IsDeleted" = FALSE, "DeletedAt" = NULL
            WHERE "Id" = @grammarId AND "IsDeleted" = TRUE;
            """, connection);
        cmd.WithNullableBigInt("grammarId", grammarId);
        return await cmd.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    internal static async Task SyncKanjiComponentsInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        int vocabularyId,
        string word,
        IReadOnlyList<int>? explicitKanjiIds,
        CancellationToken cancellationToken)
    {
        await using (var deleteCmd = new NpgsqlCommand(
            """DELETE FROM public."KanjiComponents" WHERE "VocabularyId" = @vocabularyId;""",
            connection,
            transaction))
        {
            deleteCmd.WithNullableInt("vocabularyId", vocabularyId);
            await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        var orderedKanjiIds = explicitKanjiIds is { Count: > 0 }
            ? explicitKanjiIds.Distinct().ToList()
            : await ResolveKanjiIdsFromWordAsync(connection, transaction, word, cancellationToken);

        for (var index = 0; index < orderedKanjiIds.Count; index++)
        {
            await using var insertCmd = new NpgsqlCommand("""
                INSERT INTO public."KanjiComponents" ("VocabularyId", "KanjiId", "Order")
                VALUES (@vocabularyId, @kanjiId, @order)
                ON CONFLICT ("VocabularyId", "KanjiId") DO UPDATE SET "Order" = EXCLUDED."Order";
                """, connection, transaction);
            insertCmd
                .WithNullableInt("vocabularyId", vocabularyId)
                .WithNullableInt("kanjiId", orderedKanjiIds[index])
                .WithNullableInt("order", index + 1);
            await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<List<int>> ResolveKanjiIdsFromWordAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        string word,
        CancellationToken cancellationToken)
    {
        var characters = JapaneseTextParser.ExtractOrderedUniqueKanjiCharacters(word);
        if (characters.Count == 0)
        {
            return [];
        }

        await using var cmd = new NpgsqlCommand("""
            SELECT "Character", "Id"
            FROM public."Kanji"
            WHERE "Character" = ANY(@characters);
            """, connection, transaction);
        cmd.WithTextArray("characters", [.. characters]);

        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            map[reader.GetString(0)] = reader.GetInt32(1);
        }

        return characters.Where(map.ContainsKey).Select(ch => map[ch]).ToList();
    }

    private static async Task ReplaceGrammarExamplesInTransactionAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        long grammarId,
        IReadOnlyList<GrammarExampleInput> examples,
        CancellationToken cancellationToken)
    {
        await using (var deleteCmd = new NpgsqlCommand(
            """DELETE FROM public."GrammarExamples" WHERE "GrammarId" = @grammarId;""",
            connection,
            transaction))
        {
            deleteCmd.WithNullableBigInt("grammarId", grammarId);
            await deleteCmd.ExecuteNonQueryAsync(cancellationToken);
        }

        var order = 0;
        foreach (var example in examples.Where(item => !string.IsNullOrWhiteSpace(item.JapaneseText)))
        {
            await using var insertCmd = new NpgsqlCommand("""
                INSERT INTO public."GrammarExamples" ("GrammarId", "JapaneseText", "Reading", "MeaningVi", "OrderIndex")
                VALUES (@grammarId, @japaneseText, @reading, @meaningVi, @orderIndex);
                """, connection, transaction);
            insertCmd
                .WithNullableBigInt("grammarId", grammarId)
                .WithNullableText("japaneseText", example.JapaneseText.Trim())
                .WithNullableText("reading", example.Reading?.Trim())
                .WithNullableText("meaningVi", example.MeaningVi?.Trim())
                .WithNullableInt("orderIndex", example.OrderIndex > 0 ? example.OrderIndex : order++);
            await insertCmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}

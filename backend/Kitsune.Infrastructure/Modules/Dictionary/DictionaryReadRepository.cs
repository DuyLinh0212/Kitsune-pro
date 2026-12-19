using Kitsune.Application.Common.Interfaces;
using Kitsune.Application.Common.Pagination;
using Kitsune.Application.Modules.Dictionary;
using Kitsune.Domain.Enums;
using Kitsune.Infrastructure.Persistence;
using Npgsql;

namespace Kitsune.Infrastructure.Modules.Dictionary;

public sealed class DictionaryReadRepository(IDatabaseConnectionFactory connectionFactory)
    : IDictionaryReadRepository
{
    public async Task<IReadOnlyList<LanguageDto>> GetAllLanguagesAsync(CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "LanguageCode", "LanguageName", "IconUrl", "IsActive"
            FROM public."Languages"
            ORDER BY "Id" ASC;
            """, connection);

        var items = new List<LanguageDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new LanguageDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetBoolean(4)));
        }

        return items;
    }

    public async Task<IReadOnlyList<RadicalDto>> GetAllRadicalsAsync(
        string? keyword = null,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        var pattern = string.IsNullOrWhiteSpace(keyword) ? null : $"%{keyword.Trim()}%";
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                r."Id", r."RadicalCharacter", r."RadicalName", r."EnglishName", r."Description",
                (SELECT COUNT(*)::int FROM public."Kanji" k WHERE k."RadicalId" = r."Id")
            FROM public."Radical" r
            WHERE (@keyword IS NULL OR r."RadicalCharacter" ILIKE @keyword OR r."RadicalName" ILIKE @keyword OR COALESCE(r."EnglishName", '') ILIKE @keyword)
            ORDER BY r."Id" ASC;
            """, connection);
        command.WithNullableText("keyword", pattern);

        var items = new List<RadicalDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new RadicalDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetNullableString(4),
                reader.GetInt32(5)));
        }

        return items;
    }

    public async Task<PagedResult<VocabularySummaryDto>> SearchVocabulariesByFilterAsync(
        SearchVocabulariesByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<VocabularySummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Vocabularies" v
            WHERE (@keyword IS NULL OR v."Word" ILIKE @keyword OR COALESCE(v."Pronunciation", '') ILIKE @keyword OR v."Meaning" ILIKE @keyword)
              AND (@languageId IS NULL OR v."LanguageId" = @languageId)
              AND (@folderId IS NULL OR v."FolderId" = @folderId);
            """, connection))
        {
            countCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("languageId", query.LanguageId)
                .WithNullableInt("folderId", query.FolderId);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<VocabularySummaryDto>([], 0, page, pageSize);
        }

        var items = await FetchVocabularyPageAsync(
            connection,
            keywordPattern,
            query.LanguageId,
            query.FolderId,
            query.CurrentUserId,
            pageSize,
            query.Pagination.Offset,
            cancellationToken);

        var enriched = await AttachKanjiComponentsAsync(connection, items, cancellationToken);
        return new PagedResult<VocabularySummaryDto>(enriched, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyList<VocabularySummaryDto>> SearchGlobalVocabulariesRankedAsync(
        string keyword,
        int limit,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        var exact = keyword.Trim();
        var prefix = $"{exact}%";
        var contains = $"%{exact}%";

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                v."Id", v."Word", v."Pronunciation", v."Meaning", f."FolderName", l."LanguageCode",
                v."FolderId", v."LanguageId",
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."VocabularyBookmarks" vb
                    WHERE vb."UserId" = @userId AND vb."VocabularyId" = v."Id" AND vb."IsPinned" = TRUE
                ) THEN TRUE ELSE FALSE END,
                v."SpecificData"::text
            FROM public."Vocabularies" v
            LEFT JOIN public."VocabularyFolder" f ON f."Id" = v."FolderId"
            LEFT JOIN public."Languages" l ON l."Id" = v."LanguageId"
            WHERE v."Word" ILIKE @contains OR COALESCE(v."Pronunciation", '') ILIKE @contains OR v."Meaning" ILIKE @contains
            ORDER BY
                CASE
                    WHEN LOWER(v."Word") = LOWER(@exact) OR LOWER(COALESCE(v."Pronunciation", '')) = LOWER(@exact) THEN 1
                    WHEN v."Word" ILIKE @prefix OR COALESCE(v."Pronunciation", '') ILIKE @prefix THEN 2
                    WHEN v."Meaning" ILIKE @prefix THEN 3
                    ELSE 4
                END,
                LENGTH(v."Word") ASC,
                v."Id" ASC
            LIMIT @limit;
            """, connection);
        command
            .WithNullableText("exact", exact)
            .WithNullableText("prefix", prefix)
            .WithNullableText("contains", contains)
            .WithNullableInt("userId", currentUserId)
            .WithNullableInt("limit", limit);

        var rows = await ReadVocabularySummariesAsync(command, cancellationToken);
        return await AttachKanjiComponentsAsync(connection, rows, cancellationToken);
    }

    public async Task<IReadOnlyList<VocabularySummaryDto>> GetRandomVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            WITH bounds AS (
                SELECT COALESCE(MIN("Id"), 1) AS min_id, COALESCE(MAX("Id"), 1) AS max_id FROM public."Vocabularies"
            ),
            pivot AS (
                SELECT floor(random() * (max_id - min_id + 1) + min_id)::int AS start_id FROM bounds
            )
            SELECT
                v."Id", v."Word", v."Pronunciation", v."Meaning", f."FolderName", l."LanguageCode",
                v."FolderId", v."LanguageId", FALSE, v."SpecificData"::text
            FROM public."Vocabularies" v
            CROSS JOIN pivot p
            LEFT JOIN public."VocabularyFolder" f ON f."Id" = v."FolderId"
            LEFT JOIN public."Languages" l ON l."Id" = v."LanguageId"
            WHERE v."Id" >= p.start_id
            ORDER BY v."Id" ASC
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("limit", limit);

        return await ReadVocabularySummariesAsync(command, cancellationToken);
    }

    public async Task<VocabularyDetailDto?> GetVocabularyByIdAsync(
        int vocabularyId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                v."Id", v."FolderId", f."FolderName", v."LanguageId", l."LanguageCode",
                v."Word", v."Pronunciation", v."Meaning", v."SpecificData"::text, v."CreatedAt",
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."VocabularyBookmarks" vb
                    WHERE vb."UserId" = @userId AND vb."VocabularyId" = v."Id" AND vb."IsPinned" = TRUE
                ) THEN TRUE ELSE FALSE END,
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."SRSCards" sc
                    WHERE sc."UserId" = @userId AND sc."VocabularyId" = v."Id"
                ) THEN TRUE ELSE FALSE END
            FROM public."Vocabularies" v
            LEFT JOIN public."VocabularyFolder" f ON f."Id" = v."FolderId"
            LEFT JOIN public."Languages" l ON l."Id" = v."LanguageId"
            WHERE v."Id" = @vocabularyId;
            """, connection);
        command.WithNullableInt("vocabularyId", vocabularyId).WithNullableInt("userId", currentUserId);

        VocabularyDetailDto? detail = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
            {
                detail = new VocabularyDetailDto(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetNullableString(2),
                    reader.GetInt32(3),
                    reader.GetNullableString(4),
                    reader.GetString(5),
                    reader.GetNullableString(6),
                    reader.GetString(7),
                    reader.GetNullableString(8),
                    reader.GetDateTime(9),
                    reader.GetBoolean(10),
                    reader.GetBoolean(11),
                    []);
            }
        }

        if (detail is null)
        {
            return null;
        }

        var componentMap = await FetchKanjiComponentsMapAsync(connection, [vocabularyId], cancellationToken);
        return detail with { KanjiComponents = componentMap.GetValueOrDefault(vocabularyId) ?? [] };
    }

    public async Task<bool> IsVocabularyBookmarkedAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return false;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT EXISTS(
                SELECT 1 FROM public."VocabularyBookmarks"
                WHERE "UserId" = @userId AND "VocabularyId" = @vocabularyId AND "IsPinned" = TRUE
            );
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableInt("vocabularyId", vocabularyId);

        return Convert.ToBoolean(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<SrsCardMembershipDto> GetVocabularySrsStatusAsync(
        int userId,
        int vocabularyId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new SrsCardMembershipDto(false, null, null);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "BoxLevel"
            FROM public."SRSCards"
            WHERE "UserId" = @userId AND "VocabularyId" = @vocabularyId
            LIMIT 1;
            """, connection);
        command.WithNullableInt("userId", userId).WithNullableInt("vocabularyId", vocabularyId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new SrsCardMembershipDto(true, reader.GetInt32(0), reader.GetInt32(1))
            : new SrsCardMembershipDto(false, null, null);
    }

    public async Task<PagedResult<KanjiSummaryDto>> SearchKanjiByFilterAsync(
        SearchKanjiByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<KanjiSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? jlptFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Kanji" k
            WHERE (@keyword IS NULL OR k."Character" ILIKE @keyword OR k."AmHanViet" ILIKE @keyword OR k."Meaning" ILIKE @keyword OR COALESCE(k."Onyomi", '') ILIKE @keyword OR COALESCE(k."Kunyomi", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR k."JlptLevel" = @jlptLevel)
              AND (@radicalId IS NULL OR k."RadicalId" = @radicalId);
            """, connection))
        {
            countCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableInt("radicalId", query.RadicalId);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<KanjiSummaryDto>([], 0, page, pageSize);
        }

        var items = new List<KanjiSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand("""
            SELECT
                k."Id", k."Character", k."Onyomi", k."Kunyomi", k."AmHanViet",
                k."Meaning", k."StrokeCount", k."JlptLevel", r."RadicalCharacter",
                k."RadicalId", k."Mnemonic",
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."KanjiBookmarks" kb
                    WHERE kb."UserId" = @userId AND kb."KanjiId" = k."Id"
                ) THEN TRUE ELSE FALSE END
            FROM public."Kanji" k
            LEFT JOIN public."Radical" r ON r."Id" = k."RadicalId"
            WHERE (@keyword IS NULL OR k."Character" ILIKE @keyword OR k."AmHanViet" ILIKE @keyword OR k."Meaning" ILIKE @keyword OR COALESCE(k."Onyomi", '') ILIKE @keyword OR COALESCE(k."Kunyomi", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR k."JlptLevel" = @jlptLevel)
              AND (@radicalId IS NULL OR k."RadicalId" = @radicalId)
            ORDER BY k."JlptLevel" DESC NULLS LAST, k."StrokeCount" ASC, k."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableInt("radicalId", query.RadicalId)
                .WithNullableInt("userId", query.CurrentUserId)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(MapKanjiSummary(reader));
            }
        }

        return new PagedResult<KanjiSummaryDto>(items, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyList<KanjiSummaryDto>> GetRandomKanjiAsync(
        int limit,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return [];
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                k."Id", k."Character", k."Onyomi", k."Kunyomi", k."AmHanViet",
                k."Meaning", k."StrokeCount", k."JlptLevel", r."RadicalCharacter",
                k."RadicalId", k."Mnemonic", FALSE
            FROM public."Kanji" k
            LEFT JOIN public."Radical" r ON r."Id" = k."RadicalId"
            ORDER BY RANDOM()
            LIMIT @limit;
            """, connection);
        command.WithNullableInt("limit", limit);

        var items = new List<KanjiSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(MapKanjiSummary(reader));
        }

        return items;
    }

    public Task<KanjiDetailDto?> GetKanjiByIdAsync(
        int kanjiId,
        int? currentUserId,
        CancellationToken cancellationToken = default) =>
        FetchKanjiDetailInternalAsync(kanjiId, null, currentUserId, cancellationToken);

    public Task<KanjiDetailDto?> GetKanjiByCharacterAsync(
        string character,
        int? currentUserId,
        CancellationToken cancellationToken = default) =>
        FetchKanjiDetailInternalAsync(null, character, currentUserId, cancellationToken);

    public async Task<PagedResult<GrammarPointSummaryDto>> SearchGrammarPointsByFilterAsync(
        SearchGrammarPointsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = query.Pagination.NormalizedPage;
        var pageSize = query.Pagination.NormalizedPageSize;
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<GrammarPointSummaryDto>([], 0, page, pageSize);
        }

        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? jlptFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);

        int totalCount;
        await using (var countCmd = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."GrammarPoints" g
            WHERE (@includeDeleted = TRUE OR g."IsDeleted" = FALSE)
              AND (@keyword IS NULL OR g."Title" ILIKE @keyword OR g."Meaning" ILIKE @keyword OR COALESCE(g."Structure", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR g."JlptLevel" = @jlptLevel);
            """, connection))
        {
            countCmd
                .WithNullableBool("includeDeleted", query.IncludeDeleted)
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter);
            totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync(cancellationToken));
        }

        if (totalCount == 0)
        {
            return new PagedResult<GrammarPointSummaryDto>([], 0, page, pageSize);
        }

        var items = new List<GrammarPointSummaryDto>();
        await using (var dataCmd = new NpgsqlCommand("""
            SELECT
                g."Id", g."Title", g."Meaning", g."Structure", g."JlptLevel",
                (SELECT COUNT(*)::int FROM public."GrammarExamples" e WHERE e."GrammarId" = g."Id"),
                g."Explanation", g."IsDeleted"
            FROM public."GrammarPoints" g
            WHERE (@includeDeleted = TRUE OR g."IsDeleted" = FALSE)
              AND (@keyword IS NULL OR g."Title" ILIKE @keyword OR g."Meaning" ILIKE @keyword OR COALESCE(g."Structure", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR g."JlptLevel" = @jlptLevel)
            ORDER BY g."JlptLevel" DESC NULLS LAST, g."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection))
        {
            dataCmd
                .WithNullableBool("includeDeleted", query.IncludeDeleted)
                .WithNullableText("keyword", keywordPattern)
                .WithNullableInt("jlptLevel", jlptFilter)
                .WithNullableInt("limit", pageSize)
                .WithNullableInt("offset", query.Pagination.Offset);

            await using var reader = await dataCmd.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(new GrammarPointSummaryDto(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetNullableString(3),
                    reader.GetNullableInt32(4),
                    reader.GetInt32(5),
                    reader.GetNullableString(6),
                    reader.GetBoolean(7)));
            }
        }

        var grammarIds = items.Select(item => item.Id).ToArray();
        var examplesMap = await FetchGrammarExamplesMapAsync(connection, grammarIds, cancellationToken);
        var enriched = items
            .Select(item => item with { Examples = examplesMap.GetValueOrDefault(item.Id) ?? [] })
            .ToList();

        return new PagedResult<GrammarPointSummaryDto>(enriched, totalCount, page, pageSize);
    }

    public async Task<GrammarPointSummaryDto?> GetGrammarPointByIdAsync(
        long grammarId,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT "Id", "Title", "Meaning", "Structure", "JlptLevel", "Explanation", "IsDeleted"
            FROM public."GrammarPoints"
            WHERE "Id" = @grammarId;
            """, connection);
        command.WithNullableBigInt("grammarId", grammarId);

        GrammarPointSummaryDto? item = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
            {
                item = new GrammarPointSummaryDto(
                    reader.GetInt64(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetNullableString(3),
                    reader.GetNullableInt32(4),
                    0,
                    reader.GetNullableString(5),
                    reader.GetBoolean(6));
            }
        }

        if (item is null)
        {
            return null;
        }

        var examplesMap = await FetchGrammarExamplesMapAsync(connection, [grammarId], cancellationToken);
        var examples = examplesMap.GetValueOrDefault(grammarId) ?? [];
        return item with { ExampleCount = examples.Count, Examples = examples };
    }

    private async Task<KanjiDetailDto?> FetchKanjiDetailInternalAsync(
        int? kanjiId,
        string? character,
        int? currentUserId,
        CancellationToken cancellationToken)
    {
        if (!connectionFactory.IsConfigured)
        {
            return null;
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("""
            SELECT
                k."Id", k."RadicalId", r."RadicalCharacter", r."RadicalName",
                k."Character", k."Onyomi", k."Kunyomi", k."AmHanViet",
                k."Meaning", k."StrokeCount", k."JlptLevel", k."Mnemonic",
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."KanjiBookmarks" kb
                    WHERE kb."UserId" = @userId AND kb."KanjiId" = k."Id"
                ) THEN TRUE ELSE FALSE END
            FROM public."Kanji" k
            LEFT JOIN public."Radical" r ON r."Id" = k."RadicalId"
            WHERE (@kanjiId IS NOT NULL AND k."Id" = @kanjiId)
               OR (@character IS NOT NULL AND k."Character" = @character)
            LIMIT 1;
            """, connection);
        command
            .WithNullableInt("kanjiId", kanjiId)
            .WithNullableText("character", character)
            .WithNullableInt("userId", currentUserId);

        KanjiDetailDto? detail = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
            {
                detail = new KanjiDetailDto(
                    reader.GetInt32(0),
                    reader.GetNullableInt32(1),
                    reader.GetNullableString(2),
                    reader.GetNullableString(3),
                    reader.GetString(4),
                    reader.GetNullableString(5),
                    reader.GetNullableString(6),
                    reader.GetString(7),
                    reader.GetString(8),
                    reader.GetInt32(9),
                    reader.GetNullableInt32(10),
                    reader.GetNullableString(11),
                    reader.GetBoolean(12),
                    [],
                    []);
            }
        }

        if (detail is null)
        {
            return null;
        }

        var children = await FetchKanjiStructureLinksAsync(connection, detail.Id, fetchChildren: true, cancellationToken);
        var parents = await FetchKanjiStructureLinksAsync(connection, detail.Id, fetchChildren: false, cancellationToken);
        return detail with { ChildComponents = children, ParentCompounds = parents };
    }

    private static async Task<IReadOnlyList<KanjiStructureLinkDto>> FetchKanjiStructureLinksAsync(
        NpgsqlConnection connection,
        int kanjiId,
        bool fetchChildren,
        CancellationToken cancellationToken)
    {
        var sql = fetchChildren
            ? """
              SELECT k."Id", k."Character", k."AmHanViet", k."Meaning", ks."Sequence"
              FROM public."KanjiStructures" ks
              INNER JOIN public."Kanji" k ON k."Id" = ks."ChildKanjiId"
              WHERE ks."ParentKanjiId" = @kanjiId
              ORDER BY ks."Sequence" ASC;
              """
            : """
              SELECT k."Id", k."Character", k."AmHanViet", k."Meaning", ks."Sequence"
              FROM public."KanjiStructures" ks
              INNER JOIN public."Kanji" k ON k."Id" = ks."ParentKanjiId"
              WHERE ks."ChildKanjiId" = @kanjiId
              ORDER BY ks."Sequence" ASC
              LIMIT 20;
              """;

        await using var command = new NpgsqlCommand(sql, connection);
        command.WithNullableInt("kanjiId", kanjiId);

        var links = new List<KanjiStructureLinkDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            links.Add(new KanjiStructureLinkDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4)));
        }

        return links;
    }

    private static async Task<IReadOnlyList<VocabularySummaryDto>> FetchVocabularyPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? languageId,
        int? folderId,
        int? currentUserId,
        int limit,
        int offset,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT
                v."Id", v."Word", v."Pronunciation", v."Meaning", f."FolderName", l."LanguageCode",
                v."FolderId", v."LanguageId",
                CASE WHEN @userId IS NOT NULL AND EXISTS (
                    SELECT 1 FROM public."VocabularyBookmarks" vb
                    WHERE vb."UserId" = @userId AND vb."VocabularyId" = v."Id" AND vb."IsPinned" = TRUE
                ) THEN TRUE ELSE FALSE END,
                v."SpecificData"::text
            FROM public."Vocabularies" v
            LEFT JOIN public."VocabularyFolder" f ON f."Id" = v."FolderId"
            LEFT JOIN public."Languages" l ON l."Id" = v."LanguageId"
            WHERE (@keyword IS NULL OR v."Word" ILIKE @keyword OR COALESCE(v."Pronunciation", '') ILIKE @keyword OR v."Meaning" ILIKE @keyword)
              AND (@languageId IS NULL OR v."LanguageId" = @languageId)
              AND (@folderId IS NULL OR v."FolderId" = @folderId)
            ORDER BY v."Id" ASC
            LIMIT @limit OFFSET @offset;
            """, connection);
        command
            .WithNullableText("keyword", keywordPattern)
            .WithNullableInt("languageId", languageId)
            .WithNullableInt("folderId", folderId)
            .WithNullableInt("userId", currentUserId)
            .WithNullableInt("limit", limit)
            .WithNullableInt("offset", offset);

        return await ReadVocabularySummariesAsync(command, cancellationToken);
    }

    private static async Task<IReadOnlyList<VocabularySummaryDto>> ReadVocabularySummariesAsync(
        NpgsqlCommand command,
        CancellationToken cancellationToken)
    {
        var items = new List<VocabularySummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new VocabularySummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetNullableString(2),
                reader.GetString(3),
                reader.GetNullableString(4),
                reader.GetNullableString(5),
                reader.GetInt32(6),
                reader.GetInt32(7),
                reader.GetBoolean(8),
                reader.GetNullableString(9)));
        }

        return items;
    }

    private static async Task<IReadOnlyList<VocabularySummaryDto>> AttachKanjiComponentsAsync(
        NpgsqlConnection connection,
        IReadOnlyList<VocabularySummaryDto> items,
        CancellationToken cancellationToken)
    {
        if (items.Count == 0)
        {
            return items;
        }

        var ids = items.Select(item => item.Id).Distinct().ToArray();
        var componentMap = await FetchKanjiComponentsMapAsync(connection, ids, cancellationToken);
        return items
            .Select(item => item with { KanjiComponents = componentMap.GetValueOrDefault(item.Id) ?? [] })
            .ToList();
    }

    private static async Task<Dictionary<int, IReadOnlyList<KanjiComponentChipDto>>> FetchKanjiComponentsMapAsync(
        NpgsqlConnection connection,
        int[] vocabularyIds,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT kc."VocabularyId", k."Id", k."Character", k."AmHanViet", k."Meaning", kc."Order"
            FROM public."KanjiComponents" kc
            INNER JOIN public."Kanji" k ON k."Id" = kc."KanjiId"
            WHERE kc."VocabularyId" = ANY(@vocabIds)
            ORDER BY kc."VocabularyId" ASC, kc."Order" ASC;
            """, connection);
        command.WithIntArray("vocabIds", vocabularyIds);

        var grouped = new Dictionary<int, List<KanjiComponentChipDto>>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var vocabId = reader.GetInt32(0);
            if (!grouped.TryGetValue(vocabId, out var list))
            {
                list = [];
                grouped[vocabId] = list;
            }

            list.Add(new KanjiComponentChipDto(
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetInt32(5)));
        }

        return grouped.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<KanjiComponentChipDto>)pair.Value);
    }

    private static async Task<Dictionary<long, IReadOnlyList<GrammarExampleDto>>> FetchGrammarExamplesMapAsync(
        NpgsqlConnection connection,
        long[] grammarIds,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT "GrammarId", "Id", "JapaneseText", "Reading", "MeaningVi", "OrderIndex"
            FROM public."GrammarExamples"
            WHERE "GrammarId" = ANY(@grammarIds)
            ORDER BY "GrammarId" ASC, "OrderIndex" ASC, "Id" ASC;
            """, connection);
        command.WithBigIntArray("grammarIds", grammarIds);

        var grouped = new Dictionary<long, List<GrammarExampleDto>>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var grammarId = reader.GetInt64(0);
            if (!grouped.TryGetValue(grammarId, out var list))
            {
                list = [];
                grouped[grammarId] = list;
            }

            list.Add(new GrammarExampleDto(
                reader.GetInt64(1),
                reader.GetString(2),
                reader.GetNullableString(3),
                reader.GetNullableString(4),
                reader.GetInt32(5)));
        }

        return grouped.ToDictionary(pair => pair.Key, pair => (IReadOnlyList<GrammarExampleDto>)pair.Value);
    }

    private static KanjiSummaryDto MapKanjiSummary(NpgsqlDataReader reader) => new(
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetNullableString(2),
        reader.GetNullableString(3),
        reader.GetString(4),
        reader.GetString(5),
        reader.GetInt32(6),
        reader.GetNullableInt32(7),
        reader.GetNullableString(8),
        reader.GetNullableInt32(9),
        reader.GetNullableString(10),
        reader.GetBoolean(11));
}

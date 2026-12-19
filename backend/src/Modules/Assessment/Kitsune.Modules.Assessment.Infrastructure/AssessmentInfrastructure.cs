using Kitsune.Modules.Assessment.Application;
using Kitsune.Modules.Assessment.Domain;
using Kitsune.Shared.Application.Abstractions;
using Kitsune.Shared.Application.Pagination;
using Kitsune.Shared.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using NpgsqlTypes;

namespace Kitsune.Modules.Assessment.Infrastructure;

public sealed class AssessmentReadRepository(IDatabaseConnectionFactory connectionFactory) : IAssessmentReadRepository
{
    public async Task<PagedResult<ExamSummaryDto>> SearchExamsByFilterAsync(
        SearchExamsByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<ExamSummaryDto>([], 0, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        int? levelFilter = query.JlptLevel == JlptLevel.All ? null : (int)query.JlptLevel;
        bool? isPublicFilter = MapVisibility(query.Visibility);

        var totalCount = await CountExamsAsync(connection, keywordPattern, levelFilter, isPublicFilter, cancellationToken);
        var items = await FetchExamPageAsync(connection, keywordPattern, levelFilter, isPublicFilter, query.Pagination, cancellationToken);

        return new PagedResult<ExamSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    public async Task<PagedResult<QuizSummaryDto>> SearchQuizzesByFilterAsync(
        SearchQuizzesByFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!connectionFactory.IsConfigured)
        {
            return new PagedResult<QuizSummaryDto>([], 0, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
        }

        await using var connection = (NpgsqlConnection)await connectionFactory.OpenConnectionAsync(cancellationToken);
        var keywordPattern = string.IsNullOrWhiteSpace(query.Keyword) ? null : $"%{query.Keyword.Trim()}%";
        bool? isPublicFilter = MapVisibility(query.Visibility);

        var totalCount = await CountQuizzesAsync(connection, keywordPattern, isPublicFilter, cancellationToken);
        var items = await FetchQuizPageAsync(connection, keywordPattern, isPublicFilter, query.Pagination, cancellationToken);

        return new PagedResult<QuizSummaryDto>(items, totalCount, query.Pagination.NormalizedPage, query.Pagination.NormalizedPageSize);
    }

    private static bool? MapVisibility(AssessmentVisibilityFilter filter) => filter switch
    {
        AssessmentVisibilityFilter.PublicOnly => true,
        AssessmentVisibilityFilter.PrivateOnly => false,
        _ => null
    };

    private static async Task<int> CountExamsAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        bool? isPublicFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Exams" e
            WHERE e."IsDeleted" = false
              AND (@keyword IS NULL OR e."Title" ILIKE @keyword OR COALESCE(e."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR e."JlptLevel" = @jlptLevel)
              AND (@isPublic IS NULL OR e."IsPublic" = @isPublic);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublic", NpgsqlDbType.Boolean) { Value = (object?)isPublicFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<ExamSummaryDto>> FetchExamPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        int? levelFilter,
        bool? isPublicFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT e."Id", e."Title", e."Description", e."JlptLevel", e."TimeLimitInSeconds", e."IsPublic",
                   (SELECT COUNT(*)::int FROM public."ExamQuestions" q WHERE q."ExamId" = e."Id") AS question_count,
                   e."CreatedAt"
            FROM public."Exams" e
            WHERE e."IsDeleted" = false
              AND (@keyword IS NULL OR e."Title" ILIKE @keyword OR COALESCE(e."Description", '') ILIKE @keyword)
              AND (@jlptLevel IS NULL OR e."JlptLevel" = @jlptLevel)
              AND (@isPublic IS NULL OR e."IsPublic" = @isPublic)
            ORDER BY e."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("jlptLevel", NpgsqlDbType.Integer) { Value = (object?)levelFilter ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublic", NpgsqlDbType.Boolean) { Value = (object?)isPublicFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<ExamSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new ExamSummaryDto(
                reader.GetInt64(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.IsDBNull(3) ? null : reader.GetInt32(3),
                reader.IsDBNull(4) ? null : reader.GetInt32(4),
                reader.GetBoolean(5),
                reader.GetInt32(6),
                reader.GetFieldValue<DateTimeOffset>(7)));
        }

        return items;
    }

    private static async Task<int> CountQuizzesAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? isPublicFilter,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT COUNT(*)
            FROM public."Quizzes" q
            WHERE (@keyword IS NULL OR q."Title" ILIKE @keyword OR COALESCE(q."Description", '') ILIKE @keyword)
              AND (@isPublic IS NULL OR q."IsPublic" = @isPublic);
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublic", NpgsqlDbType.Boolean) { Value = (object?)isPublicFilter ?? DBNull.Value });
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<QuizSummaryDto>> FetchQuizPageAsync(
        NpgsqlConnection connection,
        string? keywordPattern,
        bool? isPublicFilter,
        PagedRequest pagination,
        CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            SELECT q."Id", q."Title", q."Description", COALESCE(m."ModeName", ''), q."TimeLimitInSeconds", q."IsPublic", q."CreatedAt"
            FROM public."Quizzes" q
            LEFT JOIN public."QuizModes" m ON m."Id" = q."QuizModeId"
            WHERE (@keyword IS NULL OR q."Title" ILIKE @keyword OR COALESCE(q."Description", '') ILIKE @keyword)
              AND (@isPublic IS NULL OR q."IsPublic" = @isPublic)
            ORDER BY q."CreatedAt" DESC
            LIMIT @limit OFFSET @offset;
            """, connection);

        command.Parameters.Add(new NpgsqlParameter("keyword", NpgsqlDbType.Text) { Value = (object?)keywordPattern ?? DBNull.Value });
        command.Parameters.Add(new NpgsqlParameter("isPublic", NpgsqlDbType.Boolean) { Value = (object?)isPublicFilter ?? DBNull.Value });
        command.Parameters.AddWithValue("limit", pagination.NormalizedPageSize);
        command.Parameters.AddWithValue("offset", pagination.Offset);

        var items = new List<QuizSummaryDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            items.Add(new QuizSummaryDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetBoolean(5),
                reader.GetDateTime(6)));
        }

        return items;
    }
}

public static class AssessmentModuleDependencyInjection
{
    public static IServiceCollection AddAssessmentModule(this IServiceCollection services)
    {
        services.AddScoped<IAssessmentReadRepository, AssessmentReadRepository>();
        services.AddScoped<SearchExamsByFilterHandler>();
        services.AddScoped<SearchQuizzesByFilterHandler>();
        return services;
    }
}

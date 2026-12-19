using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Common;

namespace Kitsune.Application.Modules.Learning;

public interface ILearningReadRepository
{
    Task<PagedResult<LearningTopicSummaryDto>> SearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LearningLessonSummaryDto>> GetLessonsByTopicIdAsync(
        long topicId,
        int? currentUserId,
        bool includeDrafts,
        CancellationToken cancellationToken = default);

    Task<LearningLessonDetailDto?> GetLessonDetailByIdAsync(
        long lessonId,
        int? currentUserId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MinigameVocabularyItemDto>> GetRandomMinigameVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeSkillDto>> GetAllKnowledgeSkillsAsync(
        CancellationToken cancellationToken = default);

    Task<KnowledgeGraphProfileDto> GetUserKnowledgeGraphProfileAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<KnowledgeGraphProfileDto> GetExamAttemptKnowledgeGraphAsync(
        int userId,
        long attemptId,
        CancellationToken cancellationToken = default);

    Task<UserLearningStatsDto> GetCurrentUserLearningStatsAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LeaderboardEntryDto>> GetQuizLeaderboardAsync(
        int limit,
        CancellationToken cancellationToken = default);
}

public interface ISrsRepository
{
    Task<SrsDueSummaryDto> GetGlobalDueSummaryAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<SrsSessionDto> GetGlobalSrsSessionAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<SrsSessionDto?> GetFolderSrsSessionAsync(
        int userId,
        int folderId,
        CancellationToken cancellationToken = default);

    Task<SrsSessionDto?> GetLessonSrsSessionAsync(
        int userId,
        long lessonId,
        CancellationToken cancellationToken = default);

    Task<SrsStatsOverviewDto> GetSrsStatsOverviewAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<SrsReviewResultDto?> CompleteFlashcardReviewAsync(
        int userId,
        int cardId,
        CancellationToken cancellationToken = default);

    Task<SrsReviewResultDto?> SubmitSrsQuizReviewAsync(
        int userId,
        int cardId,
        bool isCorrect,
        CancellationToken cancellationToken = default);
}

public interface ILearningWriteRepository
{
    Task<UserLessonProgressDto?> UpsertUserLessonProgressAsync(
        int userId,
        long lessonId,
        UpsertUserLessonProgressCommand command,
        CancellationToken cancellationToken = default);

    Task<LearningTopicSummaryDto> CreateTopicAsync(
        int creatorUserId,
        CreateLearningTopicCommand command,
        CancellationToken cancellationToken = default);

    Task<LearningTopicSummaryDto?> UpdateTopicAsync(
        long topicId,
        UpdateLearningTopicCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SetTopicPublishStatusAsync(
        long topicId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteDraftTopicAsync(long topicId, CancellationToken cancellationToken = default);

    Task<LearningLessonSummaryDto> CreateLessonAsync(
        CreateLearningLessonCommand command,
        CancellationToken cancellationToken = default);

    Task<LearningLessonSummaryDto?> UpdateLessonAsync(
        long lessonId,
        UpdateLearningLessonCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> SetLessonPublishStatusAsync(
        long lessonId,
        bool isPublished,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteDraftLessonAsync(long lessonId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<LessonItemDetailDto>>> AddCatalogItemsToLessonAsync(
        long lessonId,
        AddLessonItemCommand command,
        CancellationToken cancellationToken = default);

    Task<bool> RemoveLessonItemAsync(long lessonItemId, CancellationToken cancellationToken = default);

    Task<MinigameSessionDto> RecordMinigameSessionAsync(
        int userId,
        RecordMinigameSessionCommand command,
        CancellationToken cancellationToken = default);

    Task<int> IngestLearningEvidenceBatchAsync(
        int userId,
        IReadOnlyList<LearningEvidenceInput> items,
        CancellationToken cancellationToken = default);
}

public sealed class LearningApplicationService(
    ILearningReadRepository readRepository,
    ILearningWriteRepository writeRepository,
    ISrsRepository srsRepository)
{
    public Task<PagedResult<LearningTopicSummaryDto>> SearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        readRepository.SearchLearningTopicsByFilterAsync(query, cancellationToken);

    public Task<IReadOnlyList<LearningLessonSummaryDto>> GetLessonsByTopicIdAsync(
        long topicId,
        int? currentUserId,
        bool includeDrafts,
        CancellationToken cancellationToken = default) =>
        readRepository.GetLessonsByTopicIdAsync(topicId, currentUserId, includeDrafts, cancellationToken);

    public async Task<Result<LearningLessonDetailDto>> GetLessonDetailByIdAsync(
        long lessonId,
        int? currentUserId,
        CancellationToken cancellationToken = default)
    {
        var lesson = await readRepository.GetLessonDetailByIdAsync(lessonId, currentUserId, cancellationToken);
        return lesson is null
            ? Result.Failure<LearningLessonDetailDto>(new Error("Learning.NotFound", "Lesson was not found."))
            : Result.Success(lesson);
    }

    public async Task<Result<UserLessonProgressDto>> UpsertUserLessonProgressAsync(
        int userId,
        long lessonId,
        UpsertUserLessonProgressCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.CompletedItemCount < 0)
        {
            return Result.Failure<UserLessonProgressDto>(
                new Error("Validation.Progress", "Completed item count cannot be negative."));
        }

        var progress = await writeRepository.UpsertUserLessonProgressAsync(userId, lessonId, command, cancellationToken);
        return progress is null
            ? Result.Failure<UserLessonProgressDto>(new Error("Learning.NotFound", "Lesson was not found."))
            : Result.Success(progress);
    }

    public async Task<Result<LearningTopicSummaryDto>> CreateTopicAsync(
        int creatorUserId,
        CreateLearningTopicCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
        {
            return Result.Failure<LearningTopicSummaryDto>(new Error("Validation.Topic", "Topic title is required."));
        }

        return Result.Success(await writeRepository.CreateTopicAsync(creatorUserId, command, cancellationToken));
    }

    public async Task<Result<LearningTopicSummaryDto>> UpdateTopicAsync(
        long topicId,
        UpdateLearningTopicCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateTopicAsync(topicId, command, cancellationToken);
        return updated is null
            ? Result.Failure<LearningTopicSummaryDto>(new Error("Learning.NotFound", "Topic was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> SetTopicPublishStatusAsync(
        long topicId,
        bool isPublished,
        CancellationToken cancellationToken = default) =>
        await writeRepository.SetTopicPublishStatusAsync(topicId, isPublished, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Learning.NotFound", "Topic was not found."));

    public Task<Result> DeleteDraftTopicAsync(long topicId, CancellationToken cancellationToken = default) =>
        writeRepository.DeleteDraftTopicAsync(topicId, cancellationToken);

    public async Task<Result<LearningLessonSummaryDto>> CreateLessonAsync(
        CreateLearningLessonCommand command,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || command.EstimatedMinutes is < 1 or > 180)
        {
            return Result.Failure<LearningLessonSummaryDto>(
                new Error("Validation.Lesson", "Lesson title and estimated duration (1-180 min) are required."));
        }

        return Result.Success(await writeRepository.CreateLessonAsync(command, cancellationToken));
    }

    public async Task<Result<LearningLessonSummaryDto>> UpdateLessonAsync(
        long lessonId,
        UpdateLearningLessonCommand command,
        CancellationToken cancellationToken = default)
    {
        var updated = await writeRepository.UpdateLessonAsync(lessonId, command, cancellationToken);
        return updated is null
            ? Result.Failure<LearningLessonSummaryDto>(new Error("Learning.NotFound", "Lesson was not found."))
            : Result.Success(updated);
    }

    public async Task<Result> SetLessonPublishStatusAsync(
        long lessonId,
        bool isPublished,
        CancellationToken cancellationToken = default) =>
        await writeRepository.SetLessonPublishStatusAsync(lessonId, isPublished, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Learning.NotFound", "Lesson was not found."));

    public Task<Result> DeleteDraftLessonAsync(long lessonId, CancellationToken cancellationToken = default) =>
        writeRepository.DeleteDraftLessonAsync(lessonId, cancellationToken);

    public async Task<Result<IReadOnlyList<LessonItemDetailDto>>> AddCatalogItemsToLessonAsync(
        long lessonId,
        AddLessonItemCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.VocabularyId.HasValue == command.KanjiId.HasValue)
        {
            return Result.Failure<IReadOnlyList<LessonItemDetailDto>>(
                new Error("Validation.LessonItem", "Provide exactly one of vocabularyId or kanjiId."));
        }

        return await writeRepository.AddCatalogItemsToLessonAsync(lessonId, command, cancellationToken);
    }

    public async Task<Result> RemoveLessonItemAsync(long lessonItemId, CancellationToken cancellationToken = default) =>
        await writeRepository.RemoveLessonItemAsync(lessonItemId, cancellationToken)
            ? Result.Success()
            : Result.Failure(new Error("Learning.NotFound", "Lesson item was not found."));

    public Task<SrsDueSummaryDto> GetGlobalSrsDueSummaryAsync(int userId, CancellationToken cancellationToken = default) =>
        srsRepository.GetGlobalDueSummaryAsync(userId, cancellationToken);

    public Task<SrsSessionDto> GetGlobalSrsSessionAsync(int userId, CancellationToken cancellationToken = default) =>
        srsRepository.GetGlobalSrsSessionAsync(userId, cancellationToken);

    public async Task<Result<SrsSessionDto>> GetFolderSrsSessionAsync(
        int userId,
        int folderId,
        CancellationToken cancellationToken = default)
    {
        var session = await srsRepository.GetFolderSrsSessionAsync(userId, folderId, cancellationToken);
        return session is null
            ? Result.Failure<SrsSessionDto>(new Error("Learning.NotFound", "Vocabulary folder was not found."))
            : Result.Success(session);
    }

    public async Task<Result<SrsSessionDto>> GetLessonSrsSessionAsync(
        int userId,
        long lessonId,
        CancellationToken cancellationToken = default)
    {
        var session = await srsRepository.GetLessonSrsSessionAsync(userId, lessonId, cancellationToken);
        return session is null
            ? Result.Failure<SrsSessionDto>(new Error("Learning.NotFound", "Lesson was not found."))
            : Result.Success(session);
    }

    public Task<SrsStatsOverviewDto> GetSrsStatsOverviewAsync(int userId, CancellationToken cancellationToken = default) =>
        srsRepository.GetSrsStatsOverviewAsync(userId, cancellationToken);

    public async Task<Result<SrsReviewResultDto>> CompleteFlashcardReviewAsync(
        int userId,
        int cardId,
        CancellationToken cancellationToken = default)
    {
        var result = await srsRepository.CompleteFlashcardReviewAsync(userId, cardId, cancellationToken);
        return result is null
            ? Result.Failure<SrsReviewResultDto>(new Error("Learning.NotFound", "SRS card was not found."))
            : Result.Success(result);
    }

    public async Task<Result<SrsReviewResultDto>> SubmitSrsQuizReviewAsync(
        int userId,
        int cardId,
        bool isCorrect,
        CancellationToken cancellationToken = default)
    {
        var result = await srsRepository.SubmitSrsQuizReviewAsync(userId, cardId, isCorrect, cancellationToken);
        return result is null
            ? Result.Failure<SrsReviewResultDto>(new Error("Learning.NotFound", "SRS card was not found."))
            : Result.Success(result);
    }

    public Task<IReadOnlyList<MinigameVocabularyItemDto>> GetRandomMinigameVocabulariesAsync(
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetRandomMinigameVocabulariesAsync(Math.Clamp(limit, 5, 50), cancellationToken);

    public Task<MinigameSessionDto> RecordMinigameSessionAsync(
        int userId,
        RecordMinigameSessionCommand command,
        CancellationToken cancellationToken = default) =>
        writeRepository.RecordMinigameSessionAsync(userId, command, cancellationToken);

    public Task<IReadOnlyList<KnowledgeSkillDto>> GetAllKnowledgeSkillsAsync(CancellationToken cancellationToken = default) =>
        readRepository.GetAllKnowledgeSkillsAsync(cancellationToken);

    public async Task<IngestLearningEvidenceResultDto> IngestLearningEvidenceBatchAsync(
        int userId,
        IngestLearningEvidenceBatchCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.Items.Count == 0)
        {
            return new IngestLearningEvidenceResultDto(0);
        }

        var accepted = await writeRepository.IngestLearningEvidenceBatchAsync(userId, command.Items, cancellationToken);
        return new IngestLearningEvidenceResultDto(accepted);
    }

    public Task<KnowledgeGraphProfileDto> GetUserKnowledgeGraphProfileAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetUserKnowledgeGraphProfileAsync(userId, cancellationToken);

    public Task<KnowledgeGraphProfileDto> GetExamAttemptKnowledgeGraphAsync(
        int userId,
        long attemptId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetExamAttemptKnowledgeGraphAsync(userId, attemptId, cancellationToken);

    public Task<UserLearningStatsDto> GetCurrentUserLearningStatsAsync(
        int userId,
        CancellationToken cancellationToken = default) =>
        readRepository.GetCurrentUserLearningStatsAsync(userId, cancellationToken);

    public Task<IReadOnlyList<LeaderboardEntryDto>> GetQuizLeaderboardAsync(
        int limit,
        CancellationToken cancellationToken = default) =>
        readRepository.GetQuizLeaderboardAsync(Math.Clamp(limit, 1, 100), cancellationToken);
}

public sealed class SearchLearningTopicsByFilterHandler(ILearningReadRepository repository)
{
    public Task<PagedResult<LearningTopicSummaryDto>> HandleSearchLearningTopicsByFilterAsync(
        SearchLearningTopicsByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchLearningTopicsByFilterAsync(query, cancellationToken);
}

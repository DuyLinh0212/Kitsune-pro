using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Learning;

public sealed record LearningTopicSummaryDto(
    long Id,
    string Title,
    string? Description,
    int? JlptLevel,
    bool IsPublished,
    int LessonCount,
    DateTimeOffset CreatedAt,
    string? ImageUrl = null,
    int CompletedLessonCount = 0,
    double ProgressPercentage = 0);

public sealed record LearningLessonSummaryDto(
    long Id,
    long TopicId,
    string Title,
    string? Description,
    int OrderIndex,
    int EstimatedMinutes,
    bool IsPublished,
    int ItemCount,
    int CompletedItemCount,
    bool IsCompleted,
    DateTimeOffset CreatedAt);

public sealed record LessonItemDetailDto(
    long Id,
    long LessonId,
    SrsTargetType ItemType,
    long? VocabularyId,
    long? KanjiId,
    long? SourceFolderId,
    int OrderIndex,
    string PrimaryText,
    string? ReadingText,
    string MeaningText,
    string? SecondaryMeta,
    string? ExampleSentence,
    string? ExampleTranslation);

public sealed record LearningLessonDetailDto(
    long Id,
    long TopicId,
    string Title,
    string? Description,
    int OrderIndex,
    int EstimatedMinutes,
    bool IsPublished,
    int CompletedItemCount,
    long? LastItemId,
    DateTimeOffset? CompletedAt,
    IReadOnlyList<LessonItemDetailDto> Items);

public sealed record UserLessonProgressDto(
    long LessonId,
    int CompletedItemCount,
    int TotalItemCount,
    long? LastItemId,
    DateTimeOffset LastStudiedAt,
    DateTimeOffset? CompletedAt);

public sealed record SrsDueSummaryDto(
    int DueCount,
    int TotalLearnedCount,
    int VocabularyDueCount,
    int KanjiDueCount);

public sealed record SrsCardItemDto(
    int CardId,
    SrsTargetType TargetType,
    int? VocabularyId,
    int? KanjiId,
    int BoxLevel,
    decimal EaseFactor,
    int IntervalDays,
    int Repetitions,
    DateTime NextReviewDate,
    DateTime? LastReviewedAt,
    bool IsDue,
    int WrongCount,
    string PrimaryText,
    string? ReadingText,
    string MeaningText,
    string? ExtraHint);

public sealed record SrsSessionDto(
    string ScopeKind,
    long? ScopeId,
    int TotalCards,
    int DueCards,
    int NewCards,
    IReadOnlyList<SrsCardItemDto> Cards);

public sealed record SrsReviewResultDto(
    int CardId,
    int PreviousBoxLevel,
    int NewBoxLevel,
    int IntervalDays,
    int Repetitions,
    SrsRating Rating,
    DateTime NextReviewDate,
    DateTime ReviewedAt);

public sealed record SrsBoxBucketDto(int BoxLevel, int CardCount);
public sealed record SrsDailyTrendDto(string DateIso, int TotalReviews, int CorrectReviews);
public sealed record SrsWeakCardDto(int CardId, SrsTargetType TargetType, string Label, string Meaning, int WrongCount, int BoxLevel);

public sealed record SrsStatsOverviewDto(
    int TotalCards,
    int DueCards,
    int MasteredCards,
    double AccuracyPercentage,
    IReadOnlyList<SrsBoxBucketDto> BoxDistribution,
    IReadOnlyList<SrsWeakCardDto> MostMissedCards,
    IReadOnlyList<SrsDailyTrendDto> FourteenDayTrend);

public sealed record MinigameVocabularyItemDto(
    int VocabularyId,
    string Word,
    string Pronunciation,
    string Meaning);

public sealed record MinigameSessionDto(
    long Id,
    long UserId,
    MinigameType GameType,
    int Score,
    int CorrectCount,
    int WrongCount,
    int DurationSeconds,
    DateTimeOffset CreatedAt);

public sealed record KnowledgeSkillDto(
    string Code,
    string Label,
    KnowledgeSkillCategory Category);

public sealed record KnowledgeGraphNodeDto(
    string SkillCode,
    string Label,
    KnowledgeSkillCategory Category,
    int Attempts,
    int Correct,
    int ScorePercentage,
    KnowledgeNodeStatus Status,
    DateTimeOffset? LastEvidenceAt);

public sealed record KnowledgeGraphProfileDto(
    int TotalAttempts,
    double OverallAccuracyPercentage,
    IReadOnlyList<KnowledgeGraphNodeDto> Nodes);

public sealed record DailyLearningActivityDto(
    string DateIso,
    int ReviewsCount,
    int QuizAttemptsCount,
    int ExamAttemptsCount);

public sealed record UserLearningStatsDto(
    int StreakDays,
    int TotalXp,
    int SrsCardsDue,
    int TodayReviewedCount,
    int TotalQuizzesCompleted,
    int TotalExamsCompleted,
    IReadOnlyList<DailyLearningActivityDto> WeeklyActivity);

public sealed record LeaderboardEntryDto(
    int Rank,
    int UserId,
    string DisplayName,
    string? AvatarUrl,
    int QuizCount,
    double AverageAccuracyPercentage,
    int TotalCorrectAnswers);

public sealed record SearchLearningTopicsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    TopicPublishFilter PublishFilter,
    PagedRequest Pagination,
    int? CurrentUserId = null);

public sealed record CreateLearningTopicCommand(
    string Title,
    string? Description,
    string? ImageUrl,
    int? JlptLevel,
    bool IsPublished = false);

public sealed record UpdateLearningTopicCommand(
    string? Title,
    string? Description,
    string? ImageUrl,
    int? JlptLevel);

public sealed record PublishFlagCommand(bool IsPublished);

public sealed record CreateLearningLessonCommand(
    long TopicId,
    string Title,
    string? Description,
    int OrderIndex,
    int EstimatedMinutes = 10,
    bool IsPublished = false);

public sealed record UpdateLearningLessonCommand(
    string? Title,
    string? Description,
    int? OrderIndex,
    int? EstimatedMinutes);

public sealed record AddLessonItemCommand(
    long? VocabularyId,
    long? KanjiId,
    long? SourceFolderId,
    int? OrderIndex,
    string? ExampleSentence,
    string? ExampleTranslation,
    bool AutoExpandKanji = true);

public sealed record UpsertUserLessonProgressCommand(
    int CompletedItemCount,
    long? LastItemId);

public sealed record SubmitSrsQuizReviewCommand(bool IsCorrect);

public sealed record RecordMinigameSessionCommand(
    MinigameType GameType,
    int Score,
    int CorrectCount,
    int WrongCount,
    int DurationSeconds);

public sealed record LearningEvidenceInput(
    Guid? Id,
    string SkillCode,
    LearningEvidenceSourceType SourceType,
    long? SourceCardId,
    long? SourceAttemptId,
    long? SourceQuestionId,
    Guid SessionKey,
    string QuestionMode,
    KnowledgeSkillCategory? ItemType,
    long? VocabularyId,
    long? KanjiId,
    int? StrokeCount,
    bool IsCorrect,
    int? ResponseTimeMs,
    string? PropertiesJson,
    DateTimeOffset? OccurredAt);

public sealed record IngestLearningEvidenceBatchCommand(IReadOnlyList<LearningEvidenceInput> Items);
public sealed record IngestLearningEvidenceResultDto(int AcceptedCount);

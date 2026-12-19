using Kitsune.Application.Common.Pagination;
using Kitsune.Domain.Enums;

namespace Kitsune.Application.Modules.Assessment;

public sealed record QuizModeDto(
    int Id,
    string ModeCode,
    string ModeName,
    string? Description,
    bool IsActive);

public sealed record QuizSummaryDto(
    int Id,
    string Title,
    string? Description,
    string ModeName,
    int TimeLimitInSeconds,
    bool IsPublic,
    DateTime CreatedAt,
    int CreatorId = 0,
    string? CreatorName = null,
    int QuizModeId = 0,
    int AttemptCount = 0);

public sealed record QuizQuestionDto(
    int QuestionId,
    int? VocabularyId,
    int? KanjiId,
    string Prompt,
    string? SubPrompt,
    IReadOnlyList<string> Options,
    string CorrectAnswer);

public sealed record QuizDetailDto(
    int Id,
    int CreatorId,
    string? CreatorName,
    int QuizModeId,
    string ModeName,
    string Title,
    string? Description,
    int TimeLimitInSeconds,
    bool IsPublic,
    DateTime CreatedAt,
    IReadOnlyList<QuizQuestionDto> Questions);

public sealed record QuizAttemptDto(
    int Id,
    int QuizId,
    int UserId,
    string? UserName,
    int CorrectAnswersCount,
    int TotalQuestionsCount,
    decimal AccuracyPercentage,
    int TimeSpentInSeconds,
    DateTime CreatedAt);

public sealed record ExamSummaryDto(
    long Id,
    string Title,
    string? Description,
    int? JlptLevel,
    int? TimeLimitInSeconds,
    bool IsPublic,
    int QuestionCount,
    DateTimeOffset CreatedAt,
    long CreatorId = 0,
    string? CreatorName = null,
    int AttemptCount = 0,
    bool IsDeleted = false);

public sealed record ExamQuestionDto(
    long Id,
    long ExamId,
    ExamQuestionType QuestionType,
    string? QuestionText,
    string? PassageText,
    IReadOnlyList<string> Options,
    string? CorrectAnswer,
    string? Explanation,
    int OrderIndex);

public sealed record ExamDetailDto(
    long Id,
    long CreatorId,
    string? CreatorName,
    string Title,
    string? Description,
    int? JlptLevel,
    int? TimeLimitInSeconds,
    bool IsPublic,
    bool IsDeleted,
    DateTimeOffset CreatedAt,
    IReadOnlyList<ExamQuestionDto> Questions);

public sealed record ExamAttemptAnswerDto(
    long QuestionId,
    string? SelectedAnswer,
    string? CorrectAnswer,
    bool IsCorrect,
    string? Explanation);

public sealed record ExamAttemptSummaryDto(
    long Id,
    long ExamId,
    string? ExamTitle,
    long UserId,
    double AccuracyPercentage,
    int TimeSpentInSeconds,
    int CorrectAnswersCount,
    int TotalQuestionsCount,
    DateTimeOffset CreatedAt);

public sealed record ExamAttemptDetailDto(
    long Id,
    long ExamId,
    string? ExamTitle,
    long UserId,
    double AccuracyPercentage,
    int TimeSpentInSeconds,
    int CorrectAnswersCount,
    int TotalQuestionsCount,
    DateTimeOffset CreatedAt,
    IReadOnlyList<ExamAttemptAnswerDto> Answers);

public sealed record SearchQuizzesByFilterQuery(
    string? Keyword,
    AssessmentVisibilityFilter Visibility,
    PagedRequest Pagination,
    bool MineOnly = false,
    int? CurrentUserId = null);

public sealed record SearchExamsByFilterQuery(
    string? Keyword,
    JlptLevel JlptLevel,
    AssessmentVisibilityFilter Visibility,
    PagedRequest Pagination,
    bool MineOnly = false,
    bool IncludeDeleted = false,
    int? CurrentUserId = null);

public sealed record CreateQuizQuestionInput(
    int? VocabularyId,
    string QuestionText,
    IReadOnlyList<string> Options,
    string CorrectAnswer);

public sealed record CreateQuizCommand(
    int QuizModeId,
    string Title,
    string? Description,
    int TimeLimitInSeconds = 0,
    bool IsPublic = true,
    IReadOnlyList<int>? SourceFolderIds = null,
    IReadOnlyList<int>? SourceVocabularyIds = null,
    IReadOnlyList<CreateQuizQuestionInput>? Questions = null);

public sealed record UpdateVisibilityCommand(bool IsPublic);

public sealed record SubmitQuizAttemptCommand(
    int CorrectAnswersCount,
    int TotalQuestionsCount,
    int TimeSpentInSeconds);

public sealed record CreateExamQuestionInput(
    ExamQuestionType QuestionType,
    string? QuestionText,
    string? PassageText,
    IReadOnlyList<string> Options,
    string CorrectAnswer,
    string? Explanation,
    int OrderIndex);

public sealed record CreateExamCommand(
    string Title,
    string? Description,
    int? JlptLevel,
    int? TimeLimitInSeconds,
    bool IsPublic,
    IReadOnlyList<CreateExamQuestionInput> Questions);

public sealed record UpdateExamMetadataCommand(
    string? Title,
    string? Description,
    int? JlptLevel,
    int? TimeLimitInSeconds,
    bool? IsPublic);

public sealed record ExamAnswerSubmissionItem(
    long QuestionId,
    string? SelectedAnswer);

public sealed record SubmitExamAttemptCommand(
    int TimeSpentInSeconds,
    IReadOnlyList<ExamAnswerSubmissionItem> Answers);

namespace Kitsune.Domain.Enums;

public static class EnumDatabaseMapper
{
    public static string ToDatabaseValue(MinigameType gameType) => gameType switch
    {
        MinigameType.BubblePop => "BUBBLE_POP",
        MinigameType.KanaPath => "KANA_PATH",
        MinigameType.MemoryMatch => "MEMORY_MATCH",
        MinigameType.Listening => "LISTENING",
        _ => throw new ArgumentOutOfRangeException(nameof(gameType), gameType, "Unsupported minigame type.")
    };

    public static MinigameType ParseMinigameType(string value) => value.Trim().ToUpperInvariant() switch
    {
        "BUBBLE_POP" => MinigameType.BubblePop,
        "KANA_PATH" => MinigameType.KanaPath,
        "MEMORY_MATCH" => MinigameType.MemoryMatch,
        "LISTENING" => MinigameType.Listening,
        _ => throw new ArgumentException($"Invalid minigame type '{value}'.", nameof(value))
    };

    public static string ToDatabaseValue(ExamQuestionType questionType) => questionType switch
    {
        ExamQuestionType.KanjiReading => "KANJI_READING",
        ExamQuestionType.KanjiWriting => "KANJI_WRITING",
        ExamQuestionType.ContextMeaning => "CONTEXT_MEANING",
        ExamQuestionType.Synonym => "SYNONYM",
        ExamQuestionType.WordUsage => "WORD_USAGE",
        ExamQuestionType.GrammarFill => "GRAMMAR_FILL",
        ExamQuestionType.SentenceOrder => "SENTENCE_ORDER",
        ExamQuestionType.TextGrammar => "TEXT_GRAMMAR",
        ExamQuestionType.ReadingShort => "READING_SHORT",
        ExamQuestionType.ReadingMedium => "READING_MEDIUM",
        ExamQuestionType.ReadingLong => "READING_LONG",
        ExamQuestionType.ReadingCompare => "READING_COMPARE",
        ExamQuestionType.ReadingInfo => "READING_INFO",
        ExamQuestionType.Listening => "LISTENING",
        ExamQuestionType.General => "GENERAL",
        _ => "GENERAL"
    };

    public static ExamQuestionType ParseExamQuestionType(string? value) =>
        (value ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "KANJI_READING" => ExamQuestionType.KanjiReading,
            "KANJI_WRITING" => ExamQuestionType.KanjiWriting,
            "CONTEXT_MEANING" => ExamQuestionType.ContextMeaning,
            "SYNONYM" => ExamQuestionType.Synonym,
            "WORD_USAGE" => ExamQuestionType.WordUsage,
            "GRAMMAR_FILL" => ExamQuestionType.GrammarFill,
            "SENTENCE_ORDER" => ExamQuestionType.SentenceOrder,
            "TEXT_GRAMMAR" => ExamQuestionType.TextGrammar,
            "READING_SHORT" => ExamQuestionType.ReadingShort,
            "READING_MEDIUM" => ExamQuestionType.ReadingMedium,
            "READING_LONG" => ExamQuestionType.ReadingLong,
            "READING_COMPARE" => ExamQuestionType.ReadingCompare,
            "READING_INFO" => ExamQuestionType.ReadingInfo,
            "LISTENING" => ExamQuestionType.Listening,
            _ => ExamQuestionType.General
        };

    public static string ToDatabaseValue(LearningEvidenceSourceType sourceType) => sourceType switch
    {
        LearningEvidenceSourceType.Srs => "SRS",
        LearningEvidenceSourceType.Exam => "EXAM",
        LearningEvidenceSourceType.Legacy => "LEGACY",
        _ => "LEGACY"
    };

    public static string ToDatabaseValue(KnowledgeSkillCategory category) => category switch
    {
        KnowledgeSkillCategory.Vocabulary => "VOCABULARY",
        KnowledgeSkillCategory.Kanji => "KANJI",
        KnowledgeSkillCategory.Grammar => "GRAMMAR",
        KnowledgeSkillCategory.Reading => "READING",
        _ => "VOCABULARY"
    };

    public static KnowledgeSkillCategory ParseKnowledgeSkillCategory(string? value) =>
        (value ?? string.Empty).Trim().ToUpperInvariant() switch
        {
            "VOCABULARY" => KnowledgeSkillCategory.Vocabulary,
            "KANJI" => KnowledgeSkillCategory.Kanji,
            "GRAMMAR" => KnowledgeSkillCategory.Grammar,
            "READING" => KnowledgeSkillCategory.Reading,
            _ => KnowledgeSkillCategory.Vocabulary
        };

    public static string ToDatabaseValue(NotificationType notificationType) => notificationType switch
    {
        NotificationType.PostComment => "post_comment",
        NotificationType.CommentReply => "comment_reply",
        NotificationType.QuizAttempt => "quiz_attempt",
        _ => "system"
    };

    public static NotificationType ParseNotificationType(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "post_comment" => NotificationType.PostComment,
            "comment_reply" => NotificationType.CommentReply,
            "quiz_attempt" => NotificationType.QuizAttempt,
            _ => NotificationType.System
        };

    public static string ToDatabaseValue(OtpPurpose purpose) => purpose switch
    {
        OtpPurpose.PasswordReset => "PASSWORD_RESET",
        OtpPurpose.EmailVerification => "EMAIL_VERIFICATION",
        _ => "PASSWORD_RESET"
    };
}

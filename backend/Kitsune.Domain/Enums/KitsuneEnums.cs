namespace Kitsune.Domain.Enums;

public enum JlptLevel
{
    All = 0,
    N1 = 1,
    N2 = 2,
    N3 = 3,
    N4 = 4,
    N5 = 5
}

public enum LanguageCode
{
    Vietnamese = 1,
    English = 2,
    Japanese = 3
}

public enum UserRoleType
{
    User = 1,
    Admin = 2
}

public enum SrsRating
{
    Again = 1,
    Hard = 2,
    Good = 3,
    Easy = 4
}

public enum SrsTargetType
{
    Vocabulary = 1,
    Kanji = 2
}

public enum QuizModeType
{
    MultipleChoice = 1,
    Listening = 2,
    Writing = 3
}

public enum QuizDynamicMode
{
    Meaning = 1,
    Reading = 2,
    KanjiToHanViet = 3,
    Mixed = 4
}

public enum ExamQuestionType
{
    KanjiReading = 1,
    KanjiWriting = 2,
    ContextMeaning = 3,
    Synonym = 4,
    WordUsage = 5,
    GrammarFill = 6,
    SentenceOrder = 7,
    TextGrammar = 8,
    ReadingShort = 9,
    ReadingMedium = 10,
    ReadingLong = 11,
    ReadingCompare = 12,
    ReadingInfo = 13,
    Listening = 14,
    General = 15
}

public enum MinigameType
{
    BubblePop = 1,
    KanaPath = 2,
    MemoryMatch = 3,
    Listening = 4
}

public enum LearningEvidenceSourceType
{
    Srs = 1,
    Exam = 2,
    Legacy = 3
}

public enum KnowledgeSkillCategory
{
    Vocabulary = 1,
    Kanji = 2,
    Grammar = 3,
    Reading = 4
}

public enum KnowledgeNodeStatus
{
    Learning = 1,
    Weak = 2,
    Growing = 3,
    Strong = 4
}

public enum NotificationType
{
    System = 1,
    PostComment = 2,
    CommentReply = 3,
    QuizAttempt = 4
}

public enum SystemLogType
{
    All = 0,
    Quiz = 1,
    Srs = 2,
    Activity = 3,
    Exception = 4
}

public enum GlobalSearchEntityKind
{
    Post = 1,
    Quiz = 2,
    Vocabulary = 3,
    Kanji = 4
}

public enum OtpPurpose
{
    PasswordReset = 1,
    EmailVerification = 2
}

public enum FolderItemCopyKind
{
    Vocabulary = 1,
    Kanji = 2
}

public enum DatabaseHealthState
{
    Healthy = 1,
    Degraded = 2,
    Unconfigured = 3
}

public enum DatabaseTargetEnvironment
{
    Local = 1,
    Staging = 2,
    Production = 3
}

public enum AccountStatusFilter
{
    All = 0,
    Active = 1,
    Inactive = 2
}

public enum DictionaryCategory
{
    Vocabulary = 1,
    Kanji = 2,
    Grammar = 3
}

public enum TopicPublishFilter
{
    All = 0,
    Published = 1,
    Draft = 2
}

public enum AssessmentVisibilityFilter
{
    All = 0,
    PublicOnly = 1,
    PrivateOnly = 2
}

public enum PostSortOrder
{
    Newest = 1,
    MostLiked = 2
}

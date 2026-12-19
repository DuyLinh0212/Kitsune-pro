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

public enum QuizModeType
{
    MultipleChoice = 1,
    Listening = 2,
    Writing = 3
}

public enum DatabaseHealthState
{
    Healthy = 1,
    Degraded = 2,
    Unconfigured = 3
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

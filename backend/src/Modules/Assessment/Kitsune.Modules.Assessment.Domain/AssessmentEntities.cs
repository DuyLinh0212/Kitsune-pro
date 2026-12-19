using Kitsune.Shared.Domain.Primitives;

namespace Kitsune.Modules.Assessment.Domain;

public enum AssessmentVisibilityFilter
{
    All = 0,
    PublicOnly = 1,
    PrivateOnly = 2
}

public sealed class ExamDefinition : Entity<long>
{
    private ExamDefinition() { }

    public long CreatorId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int? JlptLevel { get; private set; }
    public int? TimeLimitInSeconds { get; private set; }
    public bool IsPublic { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

public sealed class QuizDefinition : Entity<int>
{
    private QuizDefinition() { }

    public int CreatorId { get; private set; }
    public int QuizModeId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int TimeLimitInSeconds { get; private set; }
    public bool IsPublic { get; private set; }
    public DateTime CreatedAt { get; private set; }
}

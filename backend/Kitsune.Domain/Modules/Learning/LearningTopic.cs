using Kitsune.Domain.Common;

namespace Kitsune.Domain.Modules.Learning;

public sealed class LearningTopic : Entity<long>
{
    private LearningTopic() { }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string? ImageUrl { get; private set; }
    public int? JlptLevel { get; private set; }
    public bool IsPublished { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

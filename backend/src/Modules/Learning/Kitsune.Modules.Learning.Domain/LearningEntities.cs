using Kitsune.Shared.Domain.Primitives;

namespace Kitsune.Modules.Learning.Domain;

public enum TopicPublishFilter
{
    All = 0,
    Published = 1,
    Draft = 2
}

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

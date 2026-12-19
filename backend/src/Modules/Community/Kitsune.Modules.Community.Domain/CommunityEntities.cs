using Kitsune.Shared.Domain.Primitives;

namespace Kitsune.Modules.Community.Domain;

public enum PostSortOrder
{
    Newest = 1,
    MostLiked = 2
}

public sealed class CommunityPost : Entity<int>
{
    private CommunityPost() { }

    public int UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public int LikesCount { get; private set; }
    public DateTime CreatedAt { get; private set; }
}

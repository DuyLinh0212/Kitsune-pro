using Kitsune.Domain.Common;

namespace Kitsune.Domain.Modules.Community;

public sealed class CommunityPost : Entity<int>
{
    private CommunityPost() { }

    public int UserId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public int LikesCount { get; private set; }
    public DateTime CreatedAt { get; private set; }
}

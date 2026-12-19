using Kitsune.Shared.Domain.Primitives;

namespace Kitsune.Modules.Identity.Domain.Entities;

public enum AccountStatusFilter
{
    All = 0,
    Active = 1,
    Inactive = 2
}

public sealed class UserAccount : Entity<int>
{
    private UserAccount() { }

    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? FullName { get; private set; }
    public string? AvatarUrl { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsVerified { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public static UserAccount Restore(
        int id,
        string username,
        string email,
        string? fullName,
        string? avatarUrl,
        bool isActive,
        bool isVerified,
        DateTime createdAt) => new()
    {
        Id = id,
        Username = username,
        Email = email,
        FullName = fullName,
        AvatarUrl = avatarUrl,
        IsActive = isActive,
        IsVerified = isVerified,
        CreatedAt = createdAt
    };
}

public sealed class RoleDefinition : Entity<int>
{
    private RoleDefinition() { }

    public string RoleName { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public static RoleDefinition Restore(int id, string roleName, string? description) => new()
    {
        Id = id,
        RoleName = roleName,
        Description = description
    };
}

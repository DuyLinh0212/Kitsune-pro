using Kitsune.Modules.Identity.Domain.Entities;
using Kitsune.Shared.Application.Pagination;

namespace Kitsune.Modules.Identity.Application.Abstractions;

public sealed record UserSummaryDto(
    int Id,
    string Username,
    string Email,
    string? FullName,
    string? AvatarUrl,
    bool IsActive,
    bool IsVerified,
    DateTime CreatedAt,
    IReadOnlyList<string> Roles);

public sealed record RoleSummaryDto(int Id, string RoleName, string? Description);

public sealed record SearchUsersByFilterQuery(
    string? Keyword,
    AccountStatusFilter Status,
    PagedRequest Pagination);

public interface IIdentityReadRepository
{
    Task<PagedResult<UserSummaryDto>> SearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleSummaryDto>> GetAllRolesAsync(
        CancellationToken cancellationToken = default);
}

public sealed class SearchUsersByFilterHandler(IIdentityReadRepository repository)
{
    public Task<PagedResult<UserSummaryDto>> HandleSearchUsersByFilterAsync(
        SearchUsersByFilterQuery query,
        CancellationToken cancellationToken = default) =>
        repository.SearchUsersByFilterAsync(query, cancellationToken);
}

public sealed class GetAllRolesHandler(IIdentityReadRepository repository)
{
    public Task<IReadOnlyList<RoleSummaryDto>> HandleGetAllRolesAsync(
        CancellationToken cancellationToken = default) =>
        repository.GetAllRolesAsync(cancellationToken);
}

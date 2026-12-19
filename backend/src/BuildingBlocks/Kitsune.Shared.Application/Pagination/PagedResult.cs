namespace Kitsune.Shared.Application.Pagination;

public sealed record PagedRequest(int Page = 1, int PageSize = 12)
{
    public const int MaxPageSize = 50;
    public const int DefaultPageSize = 12;

    public int NormalizedPage => Page < 1 ? 1 : Page;
    public int NormalizedPageSize => PageSize switch
    {
        < 1 => DefaultPageSize,
        > MaxPageSize => MaxPageSize,
        _ => PageSize
    };

    public int Offset => (NormalizedPage - 1) * NormalizedPageSize;
}

public sealed record PagedResult<TItem>(
    IReadOnlyList<TItem> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => PageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)PageSize)
        : 0;
}

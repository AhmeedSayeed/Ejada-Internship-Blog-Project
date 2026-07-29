namespace Contract;

// Mirrors Infrastructure.Repository.PagedResult<T> on the API side —
// Web can't reference Infrastructure, so this is a dependency-free
// copy of the same shape for deserializing paged API responses.
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = new List<T>();
    public int PageIndex { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}

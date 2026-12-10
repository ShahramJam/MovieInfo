namespace MovieInfo.Shared.DTOs.Paging;

/// <summary>
/// Wraps a paginated collection of items together with pagination metadata.
/// </summary>
/// <typeparam name="T">The type of items contained in the page.</typeparam>
/// <param name="Data">The items belonging to the current page.</param>
/// <param name="Meta">Pagination metadata including total items, current page, total pages, and page size.</param>
public sealed record PagedResult<T>(
    IReadOnlyList<T> Data,
    PaginationMeta Meta)
{
    public static PagedResult<T> Create(
        IReadOnlyList<T> items,
        int totalItems,
        PaginationParams pagination)
    {
        var totalPages = (int)Math.Ceiling(totalItems / (double)pagination.PageSize);

        return new PagedResult<T>(
            items,
            new PaginationMeta(totalItems, pagination.Page, totalPages, pagination.PageSize));
    }

    public PagedResult<TResult> Map<TResult>(Func<T, TResult> selector) => new([.. Data.Select(selector)], Meta);
}

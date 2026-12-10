namespace MovieInfo.Shared.DTOs.Paging;

/// <summary>
/// Metadata describing the pagination state of a collection response.
/// </summary>
/// <param name="TotalItems" example="42">The total number of matching items across all pages.</param>
/// <param name="CurrentPage" example="1">The current 1-based page number.</param>
/// <param name="TotalPages" example="5">The total number of available pages.</param>
/// <param name="PageSize" example="10">The number of items returned per page.</param>
public sealed record PaginationMeta(
    int TotalItems,
    int CurrentPage,
    int TotalPages,
    int PageSize);

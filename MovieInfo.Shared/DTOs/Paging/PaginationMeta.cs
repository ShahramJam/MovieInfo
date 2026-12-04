namespace MovieInfo.Shared.DTOs.Paging;

public sealed record PaginationMeta(
    int TotalItems,
    int CurrentPage,
    int TotalPages,
    int PageSize);

namespace MovieInfo.Shared.DTOs.Paging;

/// <summary>
/// Query parameters for paginating collection endpoints.
/// </summary>
public record PaginationParams
{
    private const int MaxPageSize = 100;
    private int _pageSize = 10;
    private int _page = 1;

    /// <summary>
    /// The 1-based page number to retrieve (defaults to 1).
    /// </summary>
    /// <example>1</example>
    public int Page
    {
        get => _page;
        init => _page = value < 1 ? 1 : value;
    }

    /// <summary>
    /// The maximum number of items per page (defaults to 10, max 100).
    /// </summary>
    /// <example>10</example>
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value switch
        {
            < 1 => 10,
            > MaxPageSize => MaxPageSize,
            _ => value
        };
    }
}

namespace MovieInfo.Shared.DTOs.Paging;

/// <summary>
/// Query parameters for filtering and paginating movie listings.
/// </summary>
public sealed record MovieQueryParams : PaginationParams
{
    /// <summary>
    /// Optional genre name filter (case-insensitive).
    /// </summary>
    /// <example>Sci-Fi</example>
    public string? Genre { get; init; }

    /// <summary>
    /// Optional four-digit release year filter.
    /// </summary>
    /// <example>2010</example>
    public int? Year { get; init; }

    /// <summary>
    /// Optional actor name filter to return movies featuring a matching actor.
    /// </summary>
    /// <example>Leonardo DiCaprio</example>
    public string? Actor { get; init; }

    /// <summary>
    /// Whether to include the cast list of actors in each movie response (defaults to false).
    /// </summary>
    /// <example>false</example>
    public bool WithActors { get; init; } = false;
}

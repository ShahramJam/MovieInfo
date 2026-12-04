namespace MovieInfo.Shared.DTOs.Paging;

public sealed record MovieQueryParams : PaginationParams
{
    public string? Genre { get; init; }
    public int? Year { get; init; }
    public string? Actor { get; init; }
    public bool WithActors { get; init; } = false;
}


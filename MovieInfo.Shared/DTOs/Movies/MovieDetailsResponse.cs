namespace MovieInfo.Shared.DTOs.Movies;

public record MovieDetailsResponse(
    int Id,
    string Synopsis,
    string Language,
    decimal Budget);

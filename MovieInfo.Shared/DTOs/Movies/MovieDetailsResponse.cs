namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Represents extended metadata for a movie.
/// </summary>
/// <param name="Id" example="1">The unique identifier of the movie details record.</param>
/// <param name="Synopsis" example="A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea.">A brief plot summary of the movie.</param>
/// <param name="Language" example="English">The primary spoken language of the movie.</param>
/// <param name="Budget" example="160000000">The production budget of the movie.</param>
public record MovieDetailsResponse(
    int Id,
    string Synopsis,
    string Language,
    decimal Budget);

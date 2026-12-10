using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Request payload for fully updating an existing movie record.
/// </summary>
/// <param name="Title" example="Inception">The updated release title of the movie (1 to 200 characters).</param>
/// <param name="Year" example="2010">The updated four-digit release year of the movie (between 1888 and 2100).</param>
/// <param name="Duration" example="148">The updated runtime duration in minutes (between 1 and 1000).</param>
/// <param name="DirectorId" example="1">The unique identifier of the movie's director.</param>
/// <param name="CountryId" example="1">The unique identifier of the movie's country of origin.</param>
/// <param name="GenreIds">A non-empty list of genre identifiers associated with the movie.</param>
/// <param name="ActorIds">An optional list of actor identifiers to assign to the movie.</param>
/// <param name="MovieDetails">Optional extended metadata (synopsis, language, budget) for the movie.</param>
public record UpdateMovieRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [Range(1888, 2100)] int Year,
    [Range(1, 1000)] int Duration,
    [Range(1, int.MaxValue)] int DirectorId,
    [Range(1, int.MaxValue)] int CountryId,
    [Required, MinLength(1)] List<int> GenreIds,
    List<int>? ActorIds = null,
    MovieDetailsRequest? MovieDetails = null);

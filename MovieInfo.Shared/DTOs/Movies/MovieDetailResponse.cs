using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Reviews;

namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Represents a comprehensive view of a movie, including extended metadata, cast, and user reviews.
/// </summary>
/// <param name="Id" example="1">The unique identifier of the movie.</param>
/// <param name="Title" example="Inception">The official release title of the movie.</param>
/// <param name="Year" example="2010">The four-digit release year of the movie.</param>
/// <param name="Duration" example="148">The runtime duration of the movie in minutes.</param>
/// <param name="DirectorId" example="1">The unique identifier of the movie's director.</param>
/// <param name="DirectorName" example="Christopher Nolan">The full name of the movie's director.</param>
/// <param name="CountryId" example="1">The unique identifier of the movie's country of origin.</param>
/// <param name="CountryName" example="United States">The name of the movie's country of origin.</param>
/// <param name="Genres">The list of genre names associated with the movie.</param>
/// <param name="Actors">The cast of actors featured in the movie.</param>
/// <param name="MovieDetails">Extended metadata including synopsis, language, and budget.</param>
/// <param name="Reviews">User reviews submitted for the movie.</param>
public record MovieDetailResponse(
    int Id,
    string Title,
    int Year,
    int Duration,
    int DirectorId,
    string DirectorName,
    int CountryId,
    string CountryName,
    List<string> Genres,
    List<ActorResponse> Actors,
    MovieDetailsResponse? MovieDetails,
    List<ReviewResponse> Reviews)
    : MovieResponse(Id, Title, Year, Duration, DirectorId, DirectorName, CountryId, CountryName, Genres, Actors);

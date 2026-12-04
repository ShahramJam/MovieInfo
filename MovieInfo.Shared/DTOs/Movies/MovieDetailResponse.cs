using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Reviews;

namespace MovieInfo.Shared.DTOs.Movies;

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

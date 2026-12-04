using MovieInfo.Core.DTOs.Actors;

namespace MovieInfo.Core.DTOs.Movies;

public record MovieResponse(
    int Id,
    string Title,
    int Year,
    int Duration,
    int DirectorId,
    string DirectorName,
    int CountryId,
    string CountryName,
    List<string> Genres,
    List<ActorResponse> Actors);

using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.MovieDetails;
using MovieInfo.Core.DTOs.Reviews;
using System.Collections.Generic;

namespace MovieInfo.Core.DTOs.Movies;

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

using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Movies;

namespace MovieInfo.Services.Mappings;

public static class MovieDetailsMappings
{
    public static MovieDetailsResponse ToResponse(this MovieDetails movieDetails)
    {
        return new MovieDetailsResponse(
            movieDetails.Id,
            movieDetails.Synopsis,
            movieDetails.Language,
            movieDetails.Budget);
    }
}

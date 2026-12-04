using MovieInfo.Core.DTOs.Movies;
using MovieInfo.Core.Models;

namespace MovieInfo.Core.DTOs.Mappings;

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

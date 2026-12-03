using MovieInfo.Core.DTOs.MovieDetails;
using MovieDetailsEntity = MovieInfo.Core.Models.MovieDetails;

namespace MovieInfo.Core.DTOs.Mappings;

public static class MovieDetailsMappings
{
    public static MovieDetailsResponse ToResponse(this MovieDetailsEntity movieDetails)
    {
        return new MovieDetailsResponse(
            movieDetails.Id,
            movieDetails.Synopsis,
            movieDetails.Language,
            movieDetails.Budget);
    }
}

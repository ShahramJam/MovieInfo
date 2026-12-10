using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reports;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

/// <summary>
/// Provides analytical reports and aggregated statistics for movies, actors, and genres.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/reports
[ApiController]
public class ReportsController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves the top 5 highest-rated movies for each genre.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the top 5 movies grouped by genre.</response>
    [HttpGet("movies/top5pergenre")]
    public async Task<Ok<IReadOnlyList<GenreTopMoviesResponse>>> GetTopFiveMoviesPerGenre(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetTopFiveMoviesPerGenreAsync(ct));
    }

    /// <summary>
    /// Retrieves paginated average movie ratings per genre.
    /// </summary>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated average ratings per genre.</response>
    [HttpGet("movies/average-ratings")]
    public async Task<Ok<PagedResult<GenreAverageRatingResponse>>> GetAverageRatingsPerGenre([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetAverageRatingsPerGenreAsync(pagination, ct));
    }

    /// <summary>
    /// Retrieves the most active actors ranked by movie appearances.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the list of most active actors.</response>
    [HttpGet("actors/most-active")]
    public async Task<Ok<IReadOnlyList<ActorActivityResponse>>> GetMostActiveActors(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetMostActiveActorsAsync(ct));
    }

    /// <summary>
    /// Retrieves paginated longest movies grouped by country of origin.
    /// </summary>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated longest movies per country.</response>
    [HttpGet("movies/longest-per-country")]
    public async Task<Ok<PagedResult<CountryLongestMovieResponse>>> GetLongestMoviesPerCountry([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetLongestMoviesPerCountryAsync(pagination, ct));
    }

    /// <summary>
    /// Retrieves the movies with the highest number of user reviews.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the list of movies with the most reviews.</response>
    [HttpGet("movies/with-most-reviews")]
    public async Task<Ok<IReadOnlyList<MovieReviewCountResponse>>> GetMoviesWithMostReviews(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetMoviesWithMostReviewsAsync(ct));
    }

    /// <summary>
    /// Retrieves paginated genres ranked by popularity.
    /// </summary>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of popular genres.</response>
    [HttpGet("genres/popular")]
    public async Task<Ok<PagedResult<GenrePopularityResponse>>> GetPopularGenres([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetPopularGenresAsync(pagination, ct));
    }
}

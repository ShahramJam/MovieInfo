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

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/reports
[ApiController]
public class ReportsController(IServiceManager services) : ControllerBase
{
    [HttpGet("movies/top5pergenre")]
    public async Task<Ok<IReadOnlyList<GenreTopMoviesResponse>>> GetTopFiveMoviesPerGenre(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetTopFiveMoviesPerGenreAsync(ct));
    }

    [HttpGet("movies/average-ratings")]
    public async Task<Ok<PagedResult<GenreAverageRatingResponse>>> GetAverageRatingsPerGenre([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetAverageRatingsPerGenreAsync(pagination, ct));
    }

    [HttpGet("actors/most-active")]
    public async Task<Ok<IReadOnlyList<ActorActivityResponse>>> GetMostActiveActors(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetMostActiveActorsAsync(ct));
    }

    [HttpGet("movies/longest-per-country")]
    public async Task<Ok<PagedResult<CountryLongestMovieResponse>>> GetLongestMoviesPerCountry([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetLongestMoviesPerCountryAsync(pagination, ct));
    }

    [HttpGet("movies/with-most-reviews")]
    public async Task<Ok<IReadOnlyList<MovieReviewCountResponse>>> GetMoviesWithMostReviews(CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetMoviesWithMostReviewsAsync(ct));
    }

    [HttpGet("genres/popular")]
    public async Task<Ok<PagedResult<GenrePopularityResponse>>> GetPopularGenres([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(await services.Reports.GetPopularGenresAsync(pagination, ct));
    }
}

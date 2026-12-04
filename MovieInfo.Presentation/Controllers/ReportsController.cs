using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.DTOs.Reports;
using MovieInfo.Core.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers;

[Route("api/reports")]
[ApiController]
public class ReportsController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet("movies/top5pergenre")]
    public async Task<Ok<IReadOnlyList<GenreTopMoviesResponse>>> GetTopFiveMoviesPerGenre(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<GenreTopMoviesResponse>>(
            await unitOfWork.Reports.GetTopFiveMoviesPerGenreAsync(ct));
    }

    [HttpGet("movies/average-ratings")]
    public async Task<Ok<PagedResult<GenreAverageRatingResponse>>> GetAverageRatingsPerGenre([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(
            await unitOfWork.Reports.GetAverageRatingsPerGenreAsync(pagination, ct));
    }

    [HttpGet("actors/most-active")]
    public async Task<Ok<IReadOnlyList<ActorActivityResponse>>> GetMostActiveActors(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<ActorActivityResponse>>(
            await unitOfWork.Reports.GetMostActiveActorsAsync(ct));
    }

    [HttpGet("movies/longest-per-country")]
    public async Task<Ok<PagedResult<CountryLongestMovieResponse>>> GetLongestMoviesPerCountry([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(
            await unitOfWork.Reports.GetLongestMoviesPerCountryAsync(pagination, ct));
    }

    [HttpGet("movies/with-most-reviews")]
    public async Task<Ok<IReadOnlyList<MovieReviewCountResponse>>> GetMoviesWithMostReviews(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<MovieReviewCountResponse>>(
            await unitOfWork.Reports.GetMoviesWithMostReviewsAsync(ct));
    }

    [HttpGet("genres/popular")]
    public async Task<Ok<PagedResult<GenrePopularityResponse>>> GetPopularGenres([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    {
        return TypedResults.Ok(
            await unitOfWork.Reports.GetPopularGenresAsync(pagination, ct));
    }
}

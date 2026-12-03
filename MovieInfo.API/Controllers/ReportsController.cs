using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Reports;
using MovieInfo.Core.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Controllers;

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
    public async Task<Ok<IReadOnlyList<GenreAverageRatingResponse>>> GetAverageRatingsPerGenre(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<GenreAverageRatingResponse>>(
            await unitOfWork.Reports.GetAverageRatingsPerGenreAsync(ct));
    }

    [HttpGet("actors/most-active")]
    public async Task<Ok<IReadOnlyList<ActorActivityResponse>>> GetMostActiveActors(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<ActorActivityResponse>>(
            await unitOfWork.Reports.GetMostActiveActorsAsync(ct));
    }

    [HttpGet("movies/longest-per-country")]
    public async Task<Ok<IReadOnlyList<CountryLongestMovieResponse>>> GetLongestMoviesPerCountry(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<CountryLongestMovieResponse>>(
            await unitOfWork.Reports.GetLongestMoviesPerCountryAsync(ct));
    }

    [HttpGet("movies/with-most-reviews")]
    public async Task<Ok<IReadOnlyList<MovieReviewCountResponse>>> GetMoviesWithMostReviews(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<MovieReviewCountResponse>>(
            await unitOfWork.Reports.GetMoviesWithMostReviewsAsync(ct));
    }

    [HttpGet("genres/popular")]
    public async Task<Ok<IReadOnlyList<GenrePopularityResponse>>> GetPopularGenres(CancellationToken ct = default)
    {
        return TypedResults.Ok<IReadOnlyList<GenrePopularityResponse>>(
            await unitOfWork.Reports.GetPopularGenresAsync(ct));
    }
}
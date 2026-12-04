using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.DTOs.Reviews;
using MovieInfo.Core.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers;


[Route("api")]
[ApiController]
public class ReviewsController(IUnitOfWork unitOfWork) : ControllerBase
{
    [HttpGet("movies/{movieId:int}/reviews", Name = nameof(GetMovieReviews))]
    public async Task<Results<Ok<PagedResult<ReviewResponse>>, NotFound>> GetMovieReviews(
        int movieId,
        [FromQuery] PaginationParams pagination,
        CancellationToken ct = default)
    {
        var movieExists = await unitOfWork.Movies.ExistsAsync(movieId, ct);
        if (!movieExists)
        {
            return TypedResults.NotFound();
        }

        var pagedReviews = await unitOfWork.Reviews.GetPagedByMovieIdAsync(movieId, pagination, ct);

        return TypedResults.Ok(pagedReviews.Map(review => review.ToResponse()));
    }

    [HttpPost("movies/{movieId:int}/reviews")]
    public async Task<Results<CreatedAtRoute<ReviewResponse>, NotFound, ProblemHttpResult>> CreateMovieReview(
        int movieId,
        CreateReviewRequest request,
        CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.FindByIdAsync(movieId, ct);
        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        // Bonusregel 8: Samma recensent får inte recensera samma film två gånger
        if (await unitOfWork.Reviews.ReviewerExistsAsync(movieId, request.ReviewerName, ct))
        {
            return TypedResults.Problem(
                title: "Duplicate review",
                detail: $"Reviewer '{request.ReviewerName.Trim()}' has already reviewed this movie.",
                statusCode: StatusCodes.Status409Conflict);
        }

        // Regel 1 & 4: Max 10 recensioner, men max 5 om filmen är äldre än 20 år
        var isOlderThan20Years = (DateTime.UtcNow.Year - movie.Year) > 20;
        var maxReviews = isOlderThan20Years ? 5 : 10;

        var currentReviewCount = await unitOfWork.Reviews.CountByMovieIdAsync(movieId, ct);
        if (currentReviewCount >= maxReviews)
        {
            return TypedResults.Problem(
                title: "Maximum reviews reached",
                detail: isOlderThan20Years
                    ? "Movies older than 20 years can have at most 5 reviews."
                    : "A movie can have at most 10 reviews.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var review = request.ToEntity(movieId);

        unitOfWork.Reviews.Add(review);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.CreatedAtRoute(
            review.ToResponse(),
            nameof(GetMovieReviews),
            new { movieId });
    }

    [HttpDelete("reviews/{id:int}")]
    public async Task<Results<NoContent, NotFound>> DeleteReview(int id, CancellationToken ct = default)
    {
        var review = await unitOfWork.Reviews.FindByIdAsync(id, ct);
        if (review is null)
        {
            return TypedResults.NotFound();
        }

        unitOfWork.Reviews.Remove(review);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.NoContent();
    }
}

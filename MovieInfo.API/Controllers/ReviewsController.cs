using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.DTOs.Reviews;
using MovieInfo.Core.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Controllers;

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
    public async Task<Results<CreatedAtRoute<ReviewResponse>, NotFound>> CreateMovieReview(
        int movieId,
        CreateReviewRequest request,
        CancellationToken ct = default)
    {
        var movieExists = await unitOfWork.Movies.ExistsAsync(movieId, ct);
        if (!movieExists)
        {
            return TypedResults.NotFound();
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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.DTOs.Reviews;

using MovieInfo.Service.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers;

[Route("api")]
[ApiController]
public class ReviewsController(IServiceManager services) : ControllerBase
{
    [HttpGet("movies/{movieId:int}/reviews", Name = nameof(GetMovieReviews))]
    public async Task<Results<Ok<PagedResult<ReviewResponse>>, NotFound>> GetMovieReviews(
        int movieId,
        [FromQuery] PaginationParams pagination,
        CancellationToken ct = default)
    {
        var pagedReviews = await services.Reviews.GetMovieReviewsAsync(movieId, pagination, ct);
        return pagedReviews is null ? TypedResults.NotFound() : TypedResults.Ok(pagedReviews);
    }

    [HttpPost("movies/{movieId:int}/reviews")]
    public async Task<Results<CreatedAtRoute<ReviewResponse>, NotFound>> CreateMovieReview(
        int movieId,
        CreateReviewRequest request,
        CancellationToken ct = default)
    {
        var created = await services.Reviews.CreateMovieReviewAsync(movieId, request, ct);
        return created is null
            ? TypedResults.NotFound()
            : TypedResults.CreatedAtRoute(created, nameof(GetMovieReviews), new { movieId });
    }

    [HttpDelete("reviews/{id:int}")]
    public async Task<Results<NoContent, NotFound>> DeleteReview(int id, CancellationToken ct = default)
    {
        var deleted = await services.Reviews.DeleteReviewAsync(id, ct);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }
}

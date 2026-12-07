using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reviews;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")] // URL: /api/v1/
[ApiController]
public class ReviewsController(IServiceManager services) : ControllerBase
{
    [HttpGet("movies/{movieId:int}/reviews", Name = nameof(GetMovieReviews))]
    public async Task<Ok<PagedResult<ReviewResponse>>> GetMovieReviews(int movieId, [FromQuery] PaginationParams pagination, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Reviews.GetMovieReviewsAsync(movieId, pagination, ct));

    [HttpPost("movies/{movieId:int}/reviews")]
    public async Task<CreatedAtRoute<ReviewResponse>> CreateMovieReview(int movieId, CreateReviewRequest request, CancellationToken ct = default)
    {
        var created = await services.Reviews.CreateMovieReviewAsync(movieId, request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetMovieReviews), new { movieId });
    }

    [HttpDelete("reviews/{id:int}")]
    public async Task<NoContent> DeleteReview(int id, CancellationToken ct = default)
    {
        await services.Reviews.DeleteReviewAsync(id, ct);
        return TypedResults.NoContent();
    }
}

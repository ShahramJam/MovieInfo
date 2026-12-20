using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reviews;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
public sealed class ReviewsController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of reviews for a specific movie.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie.</param>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated reviews for the movie.</response>
    /// <response code="400">Invalid pagination query parameters.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    [HttpGet("movies/{movieId:int}/reviews")]
    public async Task<Ok<PagedResult<ReviewResponse>>> GetMovieReviews(
        int movieId,
        [FromQuery] PaginationParams pagination,
        CancellationToken ct = default)
    {
        var result = await services.Reviews.GetMovieReviewsAsync(movieId, pagination, ct);
        return TypedResults.Ok(result);
    }

    /// <summary>
    /// Adds a new review to a specific movie.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie being reviewed.</param>
    /// <param name="request">The review details to submit.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created review along with its Location header.</response>
    /// <response code="400">Validation failed or the movie has reached its review limit (max 5 reviews for movies older than 20 years).</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    /// <response code="409">This reviewer has already submitted a review for this movie.</response>
    [HttpPost("movies/{movieId:int}/reviews")]
    [Authorize]
    public async Task<Created<ReviewResponse>> CreateMovieReview(
        int movieId,
        [FromBody] CreateReviewRequest request,
        CancellationToken ct = default)
    {
        var created = await services.Reviews.CreateMovieReviewAsync(movieId, request, ct);

        var version = RouteData.Values["version"]?.ToString() ?? "1.0";
        return TypedResults.Created($"/api/v{version}/movies/{movieId}/reviews/{created.Id}", created);
    }

    /// <summary>
    /// Deletes an existing review by its unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the review to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The review was successfully deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">No review was found with the specified ID.</response>
    [HttpDelete("reviews/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<NoContent> DeleteReview(int id, CancellationToken ct = default)
    {
        await services.Reviews.DeleteReviewAsync(id, ct);
        return TypedResults.NoContent();
    }
}

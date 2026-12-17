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

/// <summary>
/// Manages user reviews associated with movies.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")] // URL: /api/v1/
[ApiController]
public class ReviewsController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of reviews for a specific movie.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie.</param>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of reviews for the movie.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    [HttpGet("movies/{movieId:int}/reviews", Name = nameof(GetMovieReviews))]
    public async Task<Ok<PagedResult<ReviewResponse>>> GetMovieReviews(int movieId, [FromQuery] PaginationParams pagination, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Reviews.GetMovieReviewsAsync(movieId, pagination, ct));

    /// <summary>
    /// Submits a new review for a specific movie.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie being reviewed.</param>
    /// <param name="request">The review rating and comment payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created review and its Location header.</response>
    /// <response code="400">The review payload is invalid.</response>
    /// <response code="401">Authentication is required to submit a review.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    /// <response code="409">A conflicting review already exists for this movie.</response>
    [HttpPost("movies/{movieId:int}/reviews")]
    [Authorize]
    public async Task<CreatedAtRoute<ReviewResponse>> CreateMovieReview(int movieId, CreateReviewRequest request, CancellationToken ct = default)
    {
        var created = await services.Reviews.CreateMovieReviewAsync(movieId, request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetMovieReviews), new { movieId });
    }

    /// <summary>
    /// Deletes an existing review by its unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the review to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The review was successfully deleted.</response>
    /// <response code="401">Authentication is required to delete a review.</response>
    /// <response code="404">No review was found with the specified ID.</response>
    [HttpDelete("reviews/{id:int}")]
    [Authorize]
    public async Task<NoContent> DeleteReview(int id, CancellationToken ct = default)
    {
        await services.Reviews.DeleteReviewAsync(id, ct);
        return TypedResults.NoContent();
    }
}

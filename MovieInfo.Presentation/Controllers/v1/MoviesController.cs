using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.Constants;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.MovieActors;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

/// <summary>
/// Manages movie records, detailed movie views, and movie-actor cast assignments.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/movies
[ApiController]
public class MoviesController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves a filtered and paginated list of movies.
    /// </summary>
    /// <param name="queryParams">Filtering, sorting, and pagination parameters.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of movies.</response>
    [HttpGet]
    public async Task<Ok<PagedResult<MovieResponse>>> GetMovies([FromQuery] MovieQueryParams queryParams, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMoviesAsync(queryParams, ct));

    /// <summary>
    /// Retrieves a specific movie by its unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the movie.</param>
    /// <param name="withActors" example="false">Whether to include the cast list in the response.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the requested movie.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    [HttpGet("{id:int}", Name = nameof(GetMovie))]
    public async Task<Ok<MovieResponse>> GetMovie(int id, [FromQuery] bool withActors = false, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMovieByIdAsync(id, withActors, ct));

    /// <summary>
    /// Retrieves comprehensive details for a specific movie, including cast, genres, and reviews.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the movie.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the detailed movie information.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    [HttpGet("{id:int}/details", Name = nameof(GetMovieDetails))]
    public async Task<Ok<MovieDetailResponse>> GetMovieDetails(int id, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMovieDetailsByIdAsync(id, ct));

    /// <summary>
    /// Creates a new movie record.
    /// </summary>
    /// <param name="request">The movie details to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created movie and its Location header.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="409">A movie with conflicting details already exists.</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<CreatedAtRoute<MovieResponse>> CreateMovie(CreateMovieRequest request, CancellationToken ct = default)
    {
        var created = await services.Movies.CreateMovieAsync(request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetMovie), new { id = created.Id });
    }

    /// <summary>
    /// Fully updates an existing movie record.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the movie to update.</param>
    /// <param name="request">The updated movie details.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The movie was successfully updated.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    /// <response code="409">The update conflicts with an existing movie record.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<NoContent> UpdateMovie(int id, UpdateMovieRequest request, CancellationToken ct = default)
    {
        await services.Movies.UpdateMovieAsync(id, request, ct);
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Partially updates an existing movie using a JSON Patch (RFC 6902) document.
    /// </summary>
    /// <remarks>
    /// Sample request:
    ///
    ///     PATCH /api/v1/movies/1
    ///     [
    ///       { "op": "replace", "path": "/title", "value": "Updated Movie Title" }
    ///     ]
    ///
    /// </remarks>
    /// <param name="id" example="1">The unique identifier of the movie to patch.</param>
    /// <param name="patchDoc">The JSON Patch operations to apply.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The movie was successfully patched.</response>
    /// <response code="400">The patch document is malformed or targets an invalid path.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    /// <response code="409">The patch operation resulted in a conflict.</response>
    [HttpPatch("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<NoContent> PatchMovie(int id, [FromBody] JsonPatchDocument<PatchMovieDto> patchDoc, CancellationToken ct = default)
    {
        await services.Movies.PatchMovieAsync(id, patchDoc, ct);
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Deletes a movie record by its unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the movie to delete.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The movie was successfully deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - CanDeleteMovies policy (Admin role and CanDeleteMovies claim) is required.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthPolicies.CanDeleteMovies)]
    public async Task<NoContent> DeleteMovie(int id, CancellationToken ct = default)
    {
        await services.Movies.DeleteMovieAsync(id, ct);
        return TypedResults.NoContent();
    }

    /// <summary>
    /// Creates a new actor and assigns them to a movie's cast.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie.</param>
    /// <param name="request">The new actor details and role information.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created and assigned actor.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">No movie was found with the specified ID.</response>
    /// <response code="409">The actor is already assigned to this movie or conflicts with an existing record.</response>
    [HttpPost("{movieId:int}/actors")]
    [Authorize(Roles = "Admin")]
    public async Task<CreatedAtRoute<ActorResponse>> AddActorToMovie(int movieId, AddMovieActorRequest request, CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorToMovieAsync(movieId, request, ct);
        return TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }

    /// <summary>
    /// Assigns an existing actor to a movie with a specific role.
    /// </summary>
    /// <param name="movieId" example="1">The unique identifier of the movie.</param>
    /// <param name="actorId" example="1">The unique identifier of the existing actor.</param>
    /// <param name="request">The role details for the actor in this movie.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the assigned actor details.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">Either the movie or the actor was not found.</response>
    /// <response code="409">The actor is already assigned to this movie.</response>
    [HttpPost("{movieId:int}/actors/{actorId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<CreatedAtRoute<ActorResponse>> AddActorToMovie(int movieId, int actorId, AddMovieActorRoleRequest request, CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorRoleToMovieAsync(movieId, actorId, request, ct);
        return TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }
}

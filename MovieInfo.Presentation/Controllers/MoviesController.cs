using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.MovieActors;
using MovieInfo.Core.DTOs.Movies;
using MovieInfo.Core.DTOs.Paging;

using MovieInfo.Service.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers;

[Route("api/movies")]
[ApiController]
public class MoviesController(IServiceManager services) : ControllerBase
{
    [HttpGet]
    public async Task<Ok<PagedResult<MovieResponse>>> GetMovies(
        [FromQuery] MovieQueryParams queryParams,
        CancellationToken ct = default)
    {
        var pagedMovies = await services.Movies.GetMoviesAsync(queryParams, ct);
        return TypedResults.Ok(pagedMovies);
    }

    [HttpGet("{id:int}", Name = nameof(GetMovie))]
    public async Task<Results<Ok<MovieResponse>, NotFound>> GetMovie(
        int id,
        [FromQuery] bool withActors = false,
        CancellationToken ct = default)
    {
        var movie = await services.Movies.GetMovieByIdAsync(id, withActors, ct);
        return movie is null ? TypedResults.NotFound() : TypedResults.Ok(movie);
    }

    [HttpGet("{id:int}/details", Name = nameof(GetMovieDetails))]
    public async Task<Results<Ok<MovieDetailResponse>, NotFound>> GetMovieDetails(int id, CancellationToken ct = default)
    {
        var movie = await services.Movies.GetMovieDetailsByIdAsync(id, ct);
        return movie is null ? TypedResults.NotFound() : TypedResults.Ok(movie);
    }

    [HttpPost]
    public async Task<CreatedAtRoute<MovieResponse>> CreateMovie(
        CreateMovieRequest request,
        CancellationToken ct = default)
    {
        var created = await services.Movies.CreateMovieAsync(request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetMovie), new { id = created.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<Results<NoContent, NotFound>> UpdateMovie(
        int id,
        UpdateMovieRequest request,
        CancellationToken ct = default)
    {
        var updated = await services.Movies.UpdateMovieAsync(id, request, ct);
        return updated ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    [HttpPatch("{id:int}")]
    public async Task<Results<NoContent, NotFound, ProblemHttpResult>> PatchMovie(
        int id,
        [FromBody] JsonPatchDocument<PatchMovieDto>? patchDoc,
        CancellationToken ct = default)
    {
        if (patchDoc is null)
        {
            return TypedResults.Problem(
                title: "Invalid patch document",
                detail: "Patch document cannot be null.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var patched = await services.Movies.PatchMovieAsync(id, patchDoc, ct);
        return patched ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound>> DeleteMovie(int id, CancellationToken ct = default)
    {
        var deleted = await services.Movies.DeleteMovieAsync(id, ct);
        return deleted ? TypedResults.NoContent() : TypedResults.NotFound();
    }

    [HttpPost("{movieId:int}/actors")]
    public async Task<Results<CreatedAtRoute<ActorResponse>, NotFound>> AddActorToMovie(
        int movieId,
        AddMovieActorRequest request,
        CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorToMovieAsync(movieId, request, ct);
        return added is null
            ? TypedResults.NotFound()
            : TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }

    [HttpPost("{movieId:int}/actors/{actorId:int}")]
    public async Task<Results<CreatedAtRoute<ActorResponse>, NotFound>> AddActorToMovie(
        int movieId,
        int actorId,
        AddMovieActorRoleRequest request,
        CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorRoleToMovieAsync(movieId, actorId, request, ct);
        return added is null
            ? TypedResults.NotFound()
            : TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }
}

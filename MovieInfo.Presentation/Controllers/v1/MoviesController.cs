using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.MovieActors;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/movies
[ApiController]
public class MoviesController(IServiceManager services) : ControllerBase
{
    [HttpGet]
    public async Task<Ok<PagedResult<MovieResponse>>> GetMovies([FromQuery] MovieQueryParams queryParams, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMoviesAsync(queryParams, ct));

    [HttpGet("{id:int}", Name = nameof(GetMovie))]
    public async Task<Ok<MovieResponse>> GetMovie(int id, [FromQuery] bool withActors = false, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMovieByIdAsync(id, withActors, ct));

    [HttpGet("{id:int}/details", Name = nameof(GetMovieDetails))]
    public async Task<Ok<MovieDetailResponse>> GetMovieDetails(int id, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Movies.GetMovieDetailsByIdAsync(id, ct));

    [HttpPost]
    public async Task<CreatedAtRoute<MovieResponse>> CreateMovie(CreateMovieRequest request, CancellationToken ct = default)
    {
        var created = await services.Movies.CreateMovieAsync(request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetMovie), new { id = created.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<NoContent> UpdateMovie(int id, UpdateMovieRequest request, CancellationToken ct = default)
    {
        await services.Movies.UpdateMovieAsync(id, request, ct);
        return TypedResults.NoContent();
    }

    [HttpPatch("{id:int}")]
    public async Task<NoContent> PatchMovie(int id, [FromBody] JsonPatchDocument<PatchMovieDto> patchDoc, CancellationToken ct = default)
    {
        await services.Movies.PatchMovieAsync(id, patchDoc, ct);
        return TypedResults.NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<NoContent> DeleteMovie(int id, CancellationToken ct = default)
    {
        await services.Movies.DeleteMovieAsync(id, ct);
        return TypedResults.NoContent();
    }

    [HttpPost("{movieId:int}/actors")]
    public async Task<CreatedAtRoute<ActorResponse>> AddActorToMovie(int movieId, AddMovieActorRequest request, CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorToMovieAsync(movieId, request, ct);
        return TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }

    [HttpPost("{movieId:int}/actors/{actorId:int}")]
    public async Task<CreatedAtRoute<ActorResponse>> AddActorToMovie(int movieId, int actorId, AddMovieActorRoleRequest request, CancellationToken ct = default)
    {
        var added = await services.Movies.AddActorRoleToMovieAsync(movieId, actorId, request, ct);
        return TypedResults.CreatedAtRoute(added, nameof(GetMovieDetails), new { id = movieId });
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.DTOs.MovieActors;
using MovieInfo.Core.DTOs.Movies;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Controllers;

[Route("api/movies")]
[ApiController]
public class MoviesController(IUnitOfWork unitOfWork) : ControllerBase
{
    private sealed record MovieRelations(
        Director Director,
        Country Country,
        List<Genre> Genres,
        List<Actor> Actors);

    [HttpGet]
    public async Task<Ok<PagedResult<MovieResponse>>> GetMovies(
        [FromQuery] MovieQueryParams queryParams,
        CancellationToken ct = default)
    {
        var pagedMovies = await unitOfWork.Movies.GetPagedMoviesAsync(queryParams, ct);

        return TypedResults.Ok(pagedMovies.Map(movie => movie.ToResponse(queryParams.WithActors)));
    }

    [HttpGet("{id:int}", Name = nameof(GetMovie))]
    public async Task<Results<Ok<MovieResponse>, NotFound>> GetMovie(
        int id,
        [FromQuery] bool withActors = false,
        CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.GetByIdAsync(id, withActors, ct);
        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(movie.ToResponse(withActors));
    }

    [HttpGet("{id:int}/details", Name = nameof(GetMovieDetails))]
    public async Task<Results<Ok<MovieDetailResponse>, NotFound>> GetMovieDetails(int id, CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.GetDetailsByIdAsync(id, ct);

        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(movie);
    }

    [HttpPost]
    public async Task<Results<CreatedAtRoute<MovieResponse>, ProblemHttpResult>> CreateMovie(
        CreateMovieRequest request,
        CancellationToken ct = default)
    {
        var (relations, error) = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        if (error is not null)
        {
            return error;
        }

        var movie = request.ToEntity(relations!.Director, relations.Country, relations.Genres, relations.Actors);

        unitOfWork.Movies.Add(movie);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.CreatedAtRoute(
            movie.ToResponse(includeActors: true),
            nameof(GetMovie),
            new { id = movie.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<Results<NoContent, NotFound, ProblemHttpResult>> UpdateMovie(
        int id,
        UpdateMovieRequest request,
        CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.GetForUpdateAsync(id, ct);
        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        var (relations, error) = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        if (error is not null)
        {
            return error;
        }

        request.UpdateEntity(movie, relations!.Director, relations.Country, relations.Genres, relations.Actors);

        await unitOfWork.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<Results<NoContent, NotFound>> DeleteMovie(int id, CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.FindByIdAsync(id, ct);
        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        unitOfWork.Movies.Remove(movie);
        await unitOfWork.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    [HttpPost("{movieId:int}/actors")]
    public async Task<Results<CreatedAtRoute<ActorResponse>, NotFound, ProblemHttpResult>> AddActorToMovie(
        int movieId,
        AddMovieActorRequest request,
        CancellationToken ct = default)
    {
        return await AddActorToMovieAsync(
            movieId,
            request.ActorId,
            actor => request.ToEntity(movieId, actor),
            ct);
    }

    [HttpPost("{movieId:int}/actors/{actorId:int}")]
    public async Task<Results<CreatedAtRoute<ActorResponse>, NotFound, ProblemHttpResult>> AddActorToMovie(
        int movieId,
        int actorId,
        AddMovieActorRoleRequest request,
        CancellationToken ct = default)
    {
        return await AddActorToMovieAsync(
            movieId,
            actorId,
            actor => request.ToEntity(movieId, actor),
            ct);
    }

    private async Task<Results<CreatedAtRoute<ActorResponse>, NotFound, ProblemHttpResult>> AddActorToMovieAsync(
        int movieId,
        int actorId,
        Func<Actor, MovieActor> createMovieActor,
        CancellationToken ct)
    {
        var movieExists = await unitOfWork.Movies.ExistsAsync(movieId, ct);
        var actor = await unitOfWork.Actors.FindByIdAsync(actorId, ct);
        if (!movieExists || actor is null)
        {
            return TypedResults.NotFound();
        }

        var associationExists = await unitOfWork.MovieActors.ExistsAsync(movieId, actorId, ct);
        if (associationExists)
        {
            return TypedResults.Problem(
                title: "Duplicate actor association",
                detail: "This actor is already associated with the movie.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var movieActor = createMovieActor(actor);
        unitOfWork.MovieActors.Add(movieActor);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.CreatedAtRoute(
            movieActor.ToResponse(),
            nameof(GetMovieDetails),
            new { id = movieId });
    }

    private async Task<(MovieRelations? Relations, ProblemHttpResult? Error)> ResolveRelationsAsync(
        int directorId,
        int countryId,
        IEnumerable<int> genreIds,
        IEnumerable<int> actorIds,
        CancellationToken ct)
    {
        var director = await unitOfWork.Directors.FindByIdAsync(directorId, ct);
        if (director is null)
        {
            return (null, BadRequestProblem("Invalid director", $"Director with ID {directorId} does not exist."));
        }

        var country = await unitOfWork.Countries.FindByIdAsync(countryId, ct);
        if (country is null)
        {
            return (null, BadRequestProblem("Invalid country", $"Country with ID {countryId} does not exist."));
        }

        var uniqueGenreIds = genreIds.Distinct().ToArray();
        if (uniqueGenreIds.Length == 0)
        {
            return (null, BadRequestProblem("Invalid genre", "At least one genre must be specified."));
        }
        var genres = await unitOfWork.Genres.GetByIdsAsync(uniqueGenreIds, ct);
        if (genres.Count != uniqueGenreIds.Length)
        {
            return (null, BadRequestProblem("Invalid genre", "One or more genre IDs do not exist."));
        }

        var uniqueActorIds = actorIds.Distinct().ToArray();
        var actors = await unitOfWork.Actors.GetByIdsAsync(uniqueActorIds, ct);
        if (actors.Count != uniqueActorIds.Length)
        {
            return (null, BadRequestProblem("Invalid actor", "One or more actor IDs do not exist."));
        }

        return (new MovieRelations(director, country, genres, actors), null);
    }

    private static ProblemHttpResult BadRequestProblem(string title, string detail) =>
        TypedResults.Problem(
            title: title,
            detail: detail,
            statusCode: StatusCodes.Status400BadRequest);
}

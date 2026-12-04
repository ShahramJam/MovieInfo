using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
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

namespace MovieInfo.Presentation.Controllers;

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
        var (relations, relationError) = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        if (relationError is not null)
        {
            return relationError;
        }

        var ruleError = await ValidateMovieBusinessRulesAsync(
            request.Title,
            request.Year,
            request.MovieDetails?.Budget ?? 0m,
            relations!.Genres,
            relations.Actors.Count,
            excludeMovieId: null,
            ct);

        if (ruleError is not null)
        {
            return ruleError;
        }

        var movie = request.ToEntity(relations.Director, relations.Country, relations.Genres, relations.Actors);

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

        var (relations, relationError) = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        if (relationError is not null)
        {
            return relationError;
        }

        var ruleError = await ValidateMovieBusinessRulesAsync(
            request.Title,
            request.Year,
            request.MovieDetails?.Budget ?? 0m,
            relations!.Genres,
            relations.Actors.Count,
            excludeMovieId: id,
            ct);

        if (ruleError is not null)
        {
            return ruleError;
        }

        request.UpdateEntity(movie, relations.Director, relations.Country, relations.Genres, relations.Actors);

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
        var movie = await unitOfWork.Movies.GetWithGenresAndActorCountAsync(movieId, ct);
        var actor = await unitOfWork.Actors.FindByIdAsync(actorId, ct);
        if (movie is null || actor is null)
        {
            return TypedResults.NotFound();
        }

        // Regel 2: Skådespelare får inte tilldelas samma film två gånger
        var associationExists = await unitOfWork.MovieActors.ExistsAsync(movieId, actorId, ct);
        if (associationExists)
        {
            return TypedResults.Problem(
                title: "Duplicate actor association",
                detail: "This actor is already associated with the movie.",
                statusCode: StatusCodes.Status409Conflict);
        }

        // Regel 5: Dokumentär får max ha 10 skådespelare
        var isDocumentary = movie.Genres.Any(g => g.Name.Equals("Documentary", StringComparison.OrdinalIgnoreCase));
        if (isDocumentary && movie.MovieActors.Count >= 10)
        {
            return BadRequestProblem(
                "Documentary actor limit exceeded",
                "A documentary cannot have more than 10 actors.");
        }

        var movieActor = createMovieActor(actor);
        unitOfWork.MovieActors.Add(movieActor);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.CreatedAtRoute(
            movieActor.ToResponse(),
            nameof(GetMovieDetails),
            new { id = movieId });
    }

    private async Task<ProblemHttpResult?> ValidateMovieBusinessRulesAsync(
        string title,
        int year,
        decimal budget,
        IReadOnlyCollection<Genre> genres,
        int actorCount,
        int? excludeMovieId,
        CancellationToken ct)
    {
        // Regel 6: Det får inte finnas fler än en film med samma namn
        if (await unitOfWork.Movies.TitleExistsAsync(title, excludeMovieId, ct))
        {
            return TypedResults.Problem(
                title: "Duplicate movie title",
                detail: $"A movie with the title '{title.Trim()}' already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        // Regel 3: Budget får inte vara negativt
        if (budget < 0m)
        {
            return BadRequestProblem("Invalid budget", "Budget cannot be negative.");
        }

        // Regel 5: En Dokumentär film får inte ha fler än 10 skådespelare och en budget över en miljon
        var isDocumentary = genres.Any(g => g.Name.Equals("Documentary", StringComparison.OrdinalIgnoreCase));
        if (isDocumentary)
        {
            if (actorCount > 10)
            {
                return BadRequestProblem(
                    "Documentary actor limit exceeded",
                    "A documentary cannot have more than 10 actors.");
            }

            if (budget > 1_000_000m)
            {
                return BadRequestProblem(
                    "Documentary budget limit exceeded",
                    "A documentary cannot have a budget over 1,000,000.");
            }
        }

        // Bonusregel 7: Premiärår får inte ligga mer än 1 år i framtiden
        var maxAllowedYear = DateTime.UtcNow.Year + 1;
        if (year < 1888 || year > maxAllowedYear)
        {
            return BadRequestProblem(
                "Invalid release year",
                $"Release year must be between 1888 and {maxAllowedYear}.");
        }

        return null;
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

    [HttpPatch("{id:int}")]
    public async Task<Results<NoContent, NotFound, ValidationProblem, ProblemHttpResult>> PatchMovie(
    int id, [FromBody] JsonPatchDocument<PatchMovieDto>? patchDoc, CancellationToken ct = default)
    {
        if (patchDoc is null)
        {
            return BadRequestProblem("Invalid patch document", "Patch document cannot be null.");
        }

        var movie = await unitOfWork.Movies.GetForUpdateAsync(id, ct);
        if (movie is null)
        {
            return TypedResults.NotFound();
        }

        // 1. Mappa nuvarande databasvärden till PatchMovieDto
        var dtoToPatch = new PatchMovieDto
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            MovieDetails = new PatchMovieDetailsDto
            {
                Synopsis = movie.MovieDetails?.Synopsis,
                Language = movie.MovieDetails?.Language,
                Budget = movie.MovieDetails?.Budget ?? 0m
            }
        };

        // 2. Applicera JSON Patch-operationerna och fånga ev. ogiltiga sökvägar/operationer i ModelState
        patchDoc.ApplyTo(dtoToPatch, ModelState);

        if (!ModelState.IsValid)
        {
            return TypedResults.ValidationProblem(ModelState.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()));
        }

        // 3. Kör DataAnnotations-validering på det patchade objektet
        if (!TryValidateModel(dtoToPatch))
        {
            return TypedResults.ValidationProblem(ModelState.ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()));
        }

        // 4. Kör dina affärsregler från Del 6 (unikt namn, budget >= 0, dokumentär-gräns, år)
        var ruleError = await ValidateMovieBusinessRulesAsync(
            dtoToPatch.Title,
            dtoToPatch.Year,
            dtoToPatch.MovieDetails.Budget,
            (IReadOnlyCollection<Genre>)movie.Genres,
            movie.MovieActors.Count,
            excludeMovieId: id,
            ct);

        if (ruleError is not null)
        {
            return ruleError;
        }

        // 5. Skriv tillbaka de patchade värdena till entiteterna
        movie.Title = dtoToPatch.Title.Trim();
        movie.Year = dtoToPatch.Year;
        movie.Duration = dtoToPatch.Duration;

        movie.MovieDetails ??= new MovieDetails();
        movie.MovieDetails.Synopsis = dtoToPatch.MovieDetails.Synopsis?.Trim() ?? string.Empty;
        movie.MovieDetails.Language = dtoToPatch.MovieDetails.Language?.Trim() ?? string.Empty;
        movie.MovieDetails.Budget = dtoToPatch.MovieDetails.Budget;

        await unitOfWork.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    private static ProblemHttpResult BadRequestProblem(string title, string detail) =>
        TypedResults.Problem(
            title: title,
            detail: detail,
            statusCode: StatusCodes.Status400BadRequest);
}

using Microsoft.AspNetCore.JsonPatch;
using Microsoft.Extensions.Logging;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Service.Contracts;
using MovieInfo.Services.Logging;
using MovieInfo.Services.Mappings;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.MovieActors;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;
 
public sealed class MovieService(IUnitOfWork unitOfWork, ILogger<MovieService> logger) : IMovieService
{
    private sealed record MovieRelations(
        Director Director,
        Country Country,
        List<Genre> Genres,
        List<Actor> Actors);

    public async Task<PagedResult<MovieResponse>> GetMoviesAsync(
        MovieQueryParams queryParams,
        CancellationToken ct = default)
    {
        logger.FetchingMovies(queryParams.Page, queryParams.PageSize);

        var pagedMovies = await unitOfWork.Movies.GetPagedMoviesAsync(queryParams, ct);
        return pagedMovies.Map(movie => movie.ToResponse(queryParams.WithActors));
    }

    public async Task<MovieResponse> GetMovieByIdAsync(int id, bool withActors, CancellationToken ct = default)
    {
        logger.FetchingMovieById(id, withActors);

        var movie = await unitOfWork.Movies.GetByIdAsync(id, withActors, ct)
            ?? throw new NotFoundException($"Movie with ID {id} was not found.");

        return movie.ToResponse(withActors);
    }

    public async Task<MovieDetailResponse> GetMovieDetailsByIdAsync(int id, CancellationToken ct = default) =>
        await unitOfWork.Movies.GetDetailsByIdAsync(id, ct)
            ?? throw new NotFoundException($"Movie with ID {id} was not found.");

    public async Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, CancellationToken ct = default)
    {
        var relations = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        await ValidateMovieBusinessRulesAsync(
            request.Title,
            request.Year,
            request.MovieDetails?.Budget ?? 0m,
            relations.Genres,
            relations.Actors.Count,
            excludeMovieId: null,
            ct);

        var movie = request.ToEntity(relations.Director, relations.Country, relations.Genres, relations.Actors);

        unitOfWork.Movies.Add(movie);
        await unitOfWork.SaveChangesAsync(ct);

        logger.MovieCreated(movie.Title, movie.Id);

        return movie.ToResponse(includeActors: true);
    }

    public async Task UpdateMovieAsync(int id, UpdateMovieRequest request, CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.GetForUpdateAsync(id, ct)
            ?? throw new NotFoundException($"Movie with ID {id} was not found.");

        var relations = await ResolveRelationsAsync(
            request.DirectorId,
            request.CountryId,
            request.GenreIds,
            request.ActorIds ?? [],
            ct);

        await ValidateMovieBusinessRulesAsync(
            request.Title,
            request.Year,
            request.MovieDetails?.Budget ?? 0m,
            relations.Genres,
            relations.Actors.Count,
            excludeMovieId: id,
            ct);

        request.UpdateEntity(movie, relations.Director, relations.Country, relations.Genres, relations.Actors);

        await unitOfWork.SaveChangesAsync(ct);
        logger.MovieUpdated(movie.Title, movie.Id);
    }

    public async Task PatchMovieAsync(
        int id,
        JsonPatchDocument<PatchMovieDto> patchDoc,
        CancellationToken ct = default)
    {
        if (patchDoc is null)
        {
            throw new BadRequestException("Patch document cannot be null.");
        }

        var movie = await unitOfWork.Movies.GetForUpdateAsync(id, ct)
            ?? throw new NotFoundException($"Movie with ID {id} was not found.");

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

        var patchErrors = new List<string>();
        patchDoc.ApplyTo(dtoToPatch, error => patchErrors.Add(error.ErrorMessage));
        if (patchErrors.Count > 0)
        {
            throw new BadRequestException(string.Join(" ", patchErrors));
        }

        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dtoToPatch, new ValidationContext(dtoToPatch), validationResults, validateAllProperties: true))
        {
            throw new BadRequestException(string.Join(" ", validationResults.Select(r => r.ErrorMessage)));
        }

        await ValidateMovieBusinessRulesAsync(
            dtoToPatch.Title,
            dtoToPatch.Year,
            dtoToPatch.MovieDetails.Budget,
            (IReadOnlyCollection<Genre>)movie.Genres,
            movie.MovieActors.Count,
            excludeMovieId: id,
            ct);

        movie.Title = dtoToPatch.Title.Trim();
        movie.Year = dtoToPatch.Year;
        movie.Duration = dtoToPatch.Duration;

        movie.MovieDetails ??= new MovieDetails();
        movie.MovieDetails.Synopsis = dtoToPatch.MovieDetails.Synopsis?.Trim() ?? string.Empty;
        movie.MovieDetails.Language = dtoToPatch.MovieDetails.Language?.Trim() ?? string.Empty;
        movie.MovieDetails.Budget = dtoToPatch.MovieDetails.Budget;

        await unitOfWork.SaveChangesAsync(ct);

        logger.MoviePatched(movie.Title, movie.Id);
    }

    public async Task DeleteMovieAsync(int id, CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.FindByIdAsync(id, ct)
            ?? throw new NotFoundException($"Movie with ID {id} was not found.");

        unitOfWork.Movies.Remove(movie);
        await unitOfWork.SaveChangesAsync(ct);

        logger.MovieDeleted(id);
    }

    public Task<ActorResponse> AddActorToMovieAsync(
        int movieId,
        AddMovieActorRequest request,
        CancellationToken ct = default) =>
        AddActorCoreAsync(movieId, request.ActorId, actor => request.ToEntity(movieId, actor), ct);

    public Task<ActorResponse> AddActorRoleToMovieAsync(
        int movieId,
        int actorId,
        AddMovieActorRoleRequest request,
        CancellationToken ct = default) =>
        AddActorCoreAsync(movieId, actorId, actor => request.ToEntity(movieId, actor), ct);

    private async Task<ActorResponse> AddActorCoreAsync(
        int movieId,
        int actorId,
        Func<Actor, MovieActor> createMovieActor,
        CancellationToken ct)
    {
        var movie = await unitOfWork.Movies.GetWithGenresAndActorCountAsync(movieId, ct)
            ?? throw new NotFoundException($"Movie with ID {movieId} was not found.");

        var actor = await unitOfWork.Actors.FindByIdAsync(actorId, ct)
            ?? throw new NotFoundException($"Actor with ID {actorId} was not found.");

        if (await unitOfWork.MovieActors.ExistsAsync(movieId, actorId, ct))
        {
            throw new ConflictException("This actor is already associated with the movie.");
        }

        var isDocumentary = movie.Genres.Any(g => g.Name.Equals("Documentary", StringComparison.OrdinalIgnoreCase));
        if (isDocumentary && movie.MovieActors.Count >= 10)
        {
            throw new BadRequestException("A documentary cannot have more than 10 actors.");
        }

        var movieActor = createMovieActor(actor);
        unitOfWork.MovieActors.Add(movieActor);
        await unitOfWork.SaveChangesAsync(ct);

        logger.ActorAddedToMovie(actorId, movieId);

        return movieActor.ToResponse();
    }

    private async Task ValidateMovieBusinessRulesAsync(
        string title,
        int year,
        decimal budget,
        IReadOnlyCollection<Genre> genres,
        int actorCount,
        int? excludeMovieId,
        CancellationToken ct)
    {
        if (await unitOfWork.Movies.TitleExistsAsync(title, excludeMovieId, ct))
        {
            throw new ConflictException($"A movie with the title '{title.Trim()}' already exists.");
        }

        if (budget < 0m)
        {
            throw new BadRequestException("Budget cannot be negative.");
        }

        var isDocumentary = genres.Any(g => g.Name.Equals("Documentary", StringComparison.OrdinalIgnoreCase));
        if (isDocumentary)
        {
            if (actorCount > 10)
            {
                throw new BadRequestException("A documentary cannot have more than 10 actors.");
            }

            if (budget > 1_000_000m)
            {
                throw new BadRequestException("A documentary cannot have a budget over 1,000,000.");
            }
        }

        var maxAllowedYear = DateTime.UtcNow.Year + 1;
        if (year < 1888 || year > maxAllowedYear)
        {
            throw new BadRequestException($"Release year must be between 1888 and {maxAllowedYear}.");
        }
    }

    private async Task<MovieRelations> ResolveRelationsAsync(
        int directorId,
        int countryId,
        IEnumerable<int> genreIds,
        IEnumerable<int> actorIds,
        CancellationToken ct)
    {
        var director = await unitOfWork.Directors.FindByIdAsync(directorId, ct)
            ?? throw new BadRequestException($"Director with ID {directorId} does not exist.");

        var country = await unitOfWork.Countries.FindByIdAsync(countryId, ct)
            ?? throw new BadRequestException($"Country with ID {countryId} does not exist.");

        var uniqueGenreIds = genreIds.Distinct().ToArray();
        if (uniqueGenreIds.Length == 0)
        {
            throw new BadRequestException("At least one genre must be specified.");
        }

        var genres = await unitOfWork.Genres.GetByIdsAsync(uniqueGenreIds, ct);
        if (genres.Count != uniqueGenreIds.Length)
        {
            throw new BadRequestException("One or more genre IDs do not exist.");
        }

        var uniqueActorIds = actorIds.Distinct().ToArray();
        var actors = await unitOfWork.Actors.GetByIdsAsync(uniqueActorIds, ct);
        if (actors.Count != uniqueActorIds.Length)
        {
            throw new BadRequestException("One or more actor IDs do not exist.");
        }

        return new MovieRelations(director, country, genres, actors);
    }
}


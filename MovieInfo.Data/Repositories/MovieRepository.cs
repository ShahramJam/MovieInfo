using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.DTOs.Movies;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using MovieInfo.Data.Extenstions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class MovieRepository(MovieInfoDbContext context) : IMovieRepository
{
    public Task<PagedResult<Movie>> GetPagedMoviesAsync(
    MovieQueryParams queryParams,
    CancellationToken ct = default)
    {
        var query = context.Movies
            .AsNoTracking()
            .Include(m => m.Director)
            .Include(m => m.Country)
            .Include(m => m.Genres)
            .AsQueryable();

        if (queryParams.WithActors)
        {
            query = query
                .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
                .AsSplitQuery();
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Genre))
        {
            var genre = queryParams.Genre.Trim();
            query = query.Where(m => m.Genres.Any(g => g.Name.Contains(genre)));
        }

        if (queryParams.Year.HasValue)
        {
            query = query.Where(m => m.Year == queryParams.Year.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Actor))
        {
            var actor = queryParams.Actor.Trim();
            query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name.Contains(actor)));
        }

        return query.OrderBy(m => m.Title).ToPagedResultAsync(queryParams, ct);
    }

    public async Task<Movie?> GetByIdAsync(int id, bool withActors, CancellationToken ct = default)
    {
        var query = context.Movies
            .AsNoTracking()
            .Include(movie => movie.Director)
            .Include(movie => movie.Country)
            .Include(movie => movie.Genres)
            .AsQueryable();

        if (withActors)
        {
            query = query
                .Include(movie => movie.MovieActors)
                .ThenInclude(movieActor => movieActor.Actor)
                .AsSplitQuery();
        }

        return await query.FirstOrDefaultAsync(movie => movie.Id == id, ct);
    }

    public async Task<MovieDetailResponse?> GetDetailsByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Movies
            .AsNoTracking()
            .Where(movie => movie.Id == id)
            .AsSplitQuery()
            .SelectDetailResponse()
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Movie?> GetForUpdateAsync(int id, CancellationToken ct = default)
    {
        return await context.Movies
            .Include(movie => movie.MovieDetails)
            .Include(movie => movie.Genres)
            .Include(movie => movie.MovieActors)
            .AsSplitQuery()
            .FirstOrDefaultAsync(movie => movie.Id == id, ct);
    }

    public async Task<Movie?> FindByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Movies.FindAsync([id], ct);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
    {
        return context.Movies.AnyAsync(movie => movie.Id == id, ct);
    }

    public void Add(Movie movie)
    {
        context.Movies.Add(movie);
    }

    public void Remove(Movie movie)
    {
        context.Movies.Remove(movie);
    }

    public Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null, CancellationToken ct = default)
    {
        var normalizedTitle = title.Trim();

        return context.Movies.AnyAsync(
            m => m.Title == normalizedTitle
                 && (!excludeMovieId.HasValue || m.Id != excludeMovieId.Value),
            ct);
    }

    public Task<Movie?> GetWithGenresAndActorCountAsync(int id, CancellationToken ct = default)
    {
        return context.Movies
            .AsNoTracking()
            .Include(m => m.Genres)
            .Include(m => m.MovieActors)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
}
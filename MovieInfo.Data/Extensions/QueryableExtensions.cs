using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reviews;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        var totalItems = await query.CountAsync(ct);

        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        return PagedResult<T>.Create(items, totalItems, pagination);
    }

    public static IQueryable<MovieDetailResponse> SelectDetailResponse(this IQueryable<Movie> movies)
    {
        return movies.Select(movie => new MovieDetailResponse(
            movie.Id,
            movie.Title,
            movie.Year,
            movie.Duration,
            movie.DirectorId,
            movie.Director.Name,
            movie.CountryId,
            movie.Country.Name,
            movie.Genres
                .Select(genre => genre.Name)
                .OrderBy(name => name)
                .ToList(),
            movie.MovieActors
                .OrderBy(movieActor => movieActor.Actor.Name)
                .Select(movieActor => new ActorResponse(
                    movieActor.Actor.Id,
                    movieActor.Actor.Name,
                    movieActor.Actor.BirthYear,
                    movieActor.Role))
                .ToList(),
            movie.MovieDetails == null
                ? null
                : new MovieDetailsResponse(
                    movie.MovieDetails.Id,
                    movie.MovieDetails.Synopsis,
                    movie.MovieDetails.Language,
                    movie.MovieDetails.Budget),
            movie.Reviews
                .OrderBy(review => review.Id)
                .Select(review => new ReviewResponse(
                    review.Id,
                    review.ReviewerName,
                    review.Comment,
                    review.Rating))
                .ToList()));
    }
}

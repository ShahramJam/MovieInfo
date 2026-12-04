using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Interfaces;
using MovieInfo.Data.Context;
using MovieInfo.Data.Extensions;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reports;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class ReportRepository(MovieInfoDbContext context) : IReportRepository
{
    public Task<List<GenreTopMoviesResponse>> GetTopFiveMoviesPerGenreAsync(CancellationToken ct = default)
    {
        return context.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .Select(g => new GenreTopMoviesResponse(
                g.Id,
                g.Name,
                g.Movies
                    .Where(m => m.Reviews.Any())
                    .OrderByDescending(m => m.Reviews.Average(r => (double)r.Rating))
                    .ThenBy(m => m.Title)
                    .Take(5)
                    .Select(m => new MovieRatingResponse(
                        m.Id,
                        m.Title,
                        m.Year,
                        m.Reviews.Average(r => (double)r.Rating),
                        m.Reviews.Count))
                    .ToList()))
            .ToListAsync(ct);
    }


    public Task<PagedResult<GenreAverageRatingResponse>> GetAverageRatingsPerGenreAsync(
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        return context.Genres
            .AsNoTracking()
            .OrderBy(genre => genre.Name)
            .Select(genre => new GenreAverageRatingResponse(
                genre.Id,
                genre.Name,
                genre.Movies
                    .SelectMany(movie => movie.Reviews)
                    .Average(review => (double?)review.Rating),
                genre.Movies
                    .SelectMany(movie => movie.Reviews)
                    .Count()))
            .ToPagedResultAsync(pagination, ct);
    }

    public async Task<List<ActorActivityResponse>> GetMostActiveActorsAsync(CancellationToken ct = default)
    {
        var maxCount = await context.Actors
            .Select(a => (int?)a.MovieActors.Count)
            .MaxAsync(ct);

        if (maxCount is null)
        {
            return [];
        }

        return await context.Actors
            .AsNoTracking()
            .Where(a => a.MovieActors.Count == maxCount.Value)
            .OrderBy(a => a.Name)
            .Select(a => new ActorActivityResponse(a.Id, a.Name, a.MovieActors.Count))
            .ToListAsync(ct);
    }

    public Task<PagedResult<CountryLongestMovieResponse>> GetLongestMoviesPerCountryAsync(
     PaginationParams pagination,
     CancellationToken ct = default)
    {
        var longestDurations = context.Movies
            .GroupBy(movie => movie.CountryId)
            .Select(group => new
            {
                CountryId = group.Key,
                Duration = group.Max(movie => movie.Duration)
            });

        return context.Movies
            .AsNoTracking()
            .Join(
                longestDurations,
                movie => new { movie.CountryId, movie.Duration },
                longest => new { longest.CountryId, longest.Duration },
                (movie, _) => movie)
            .OrderBy(movie => movie.Country.Name)
            .ThenBy(movie => movie.Title)
            .Select(movie => new CountryLongestMovieResponse(
                movie.CountryId,
                movie.Country.Name,
                movie.Id,
                movie.Title,
                movie.Year,
                movie.Duration))
            .ToPagedResultAsync(pagination, ct);
    }


    public async Task<List<MovieReviewCountResponse>> GetMoviesWithMostReviewsAsync(CancellationToken ct = default)
    {
        var maxReviews = await context.Movies
            .Select(m => (int?)m.Reviews.Count)
            .MaxAsync(ct);

        if (maxReviews is null)
        {
            return [];
        }

        return await context.Movies
            .AsNoTracking()
            .Where(m => m.Reviews.Count == maxReviews.Value)
            .OrderBy(m => m.Title)
            .Select(m => new MovieReviewCountResponse(m.Id, m.Title, m.Year, m.Reviews.Count))
            .ToListAsync(ct);
    }

    public Task<PagedResult<GenrePopularityResponse>> GetPopularGenresAsync(
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        return context.Genres
            .AsNoTracking()
            .OrderByDescending(genre => genre.Movies.Count)
            .ThenBy(genre => genre.Name)
            .Select(genre => new GenrePopularityResponse(genre.Id, genre.Name, genre.Movies.Count))
            .ToPagedResultAsync(pagination, ct);
    }

}

using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using MovieInfo.Data.Extensions;
using MovieInfo.Shared.DTOs.Paging;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class ReviewRepository(MovieInfoDbContext context) : IReviewRepository
{
    public Task<PagedResult<Review>> GetPagedByMovieIdAsync(int movieId, PaginationParams pagination, CancellationToken ct = default)
    {
        return context.Reviews
            .AsNoTracking()
            .Where(r => r.MovieId == movieId)
            .OrderByDescending(r => r.Id) // Nyaste recensionen först
            .ToPagedResultAsync(pagination, ct);
    }

    public Task<List<Review>> GetByMovieIdAsync(int movieId, CancellationToken ct = default)
    {
        return context.Reviews
            .AsNoTracking()
            .Where(review => review.MovieId == movieId)
            .OrderBy(review => review.Id)
            .ToListAsync(ct);
    }

    public async Task<Review?> FindByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Reviews.FindAsync(new object?[] { id }, ct);
    }

    public void Add(Review review)
    {
        context.Reviews.Add(review);
    }

    public void Remove(Review review)
    {
        context.Reviews.Remove(review);
    }

    public Task<int> CountByMovieIdAsync(int movieId, CancellationToken ct = default)
    {
        return context.Reviews.CountAsync(r => r.MovieId == movieId, ct);
    }

    public Task<bool> ReviewerExistsAsync(int movieId, string reviewerName, CancellationToken ct = default)
    {
        var normalizedReviewer = reviewerName.Trim();
        return context.Reviews.AnyAsync(
            r => r.MovieId == movieId && r.ReviewerName == normalizedReviewer,
            ct);
    }
}
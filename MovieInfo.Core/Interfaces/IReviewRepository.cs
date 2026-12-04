using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Paging;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IReviewRepository
{
    Task<PagedResult<Review>> GetPagedByMovieIdAsync(int movieId, PaginationParams pagination, CancellationToken ct = default);
    Task<List<Review>> GetByMovieIdAsync(int movieId, CancellationToken ct = default);
    Task<Review?> FindByIdAsync(int id, CancellationToken ct = default);
    void Add(Review review);
    void Remove(Review review);
    Task<int> CountByMovieIdAsync(int movieId, CancellationToken ct = default);
    Task<bool> ReviewerExistsAsync(int movieId, string reviewerName, CancellationToken ct = default);
}
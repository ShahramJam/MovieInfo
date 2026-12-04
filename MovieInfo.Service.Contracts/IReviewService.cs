using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.DTOs.Reviews;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Service.Contracts;

public interface IReviewService
{
    Task<PagedResult<ReviewResponse>?> GetMovieReviewsAsync(int movieId, PaginationParams pagination, CancellationToken ct = default);
    Task<ReviewResponse?> CreateMovieReviewAsync(int movieId, CreateReviewRequest request, CancellationToken ct = default);
    Task<bool> DeleteReviewAsync(int id, CancellationToken ct = default);
}

using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reports;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Service.Contracts;

public interface IReportService
{
    Task<IReadOnlyList<GenreTopMoviesResponse>> GetTopFiveMoviesPerGenreAsync(CancellationToken ct = default);
    Task<PagedResult<GenreAverageRatingResponse>> GetAverageRatingsPerGenreAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<IReadOnlyList<ActorActivityResponse>> GetMostActiveActorsAsync(CancellationToken ct = default);
    Task<PagedResult<CountryLongestMovieResponse>> GetLongestMoviesPerCountryAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<IReadOnlyList<MovieReviewCountResponse>> GetMoviesWithMostReviewsAsync(CancellationToken ct = default);
    Task<PagedResult<GenrePopularityResponse>> GetPopularGenresAsync(PaginationParams pagination, CancellationToken ct = default);
}

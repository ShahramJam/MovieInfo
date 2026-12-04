using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reports;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;


public interface IReportRepository
{
    Task<List<GenreTopMoviesResponse>> GetTopFiveMoviesPerGenreAsync(CancellationToken ct = default);
    Task<PagedResult<GenreAverageRatingResponse>> GetAverageRatingsPerGenreAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<List<ActorActivityResponse>> GetMostActiveActorsAsync(CancellationToken ct = default);
    Task<PagedResult<CountryLongestMovieResponse>> GetLongestMoviesPerCountryAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<List<MovieReviewCountResponse>> GetMoviesWithMostReviewsAsync(CancellationToken ct = default);
    Task<PagedResult<GenrePopularityResponse>> GetPopularGenresAsync(PaginationParams pagination, CancellationToken ct = default);
}

using MovieInfo.Core.Interfaces;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reports;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;

public sealed class ReportService(IUnitOfWork unitOfWork) : IReportService
{
    public async Task<IReadOnlyList<GenreTopMoviesResponse>> GetTopFiveMoviesPerGenreAsync(CancellationToken ct = default) =>
        await unitOfWork.Reports.GetTopFiveMoviesPerGenreAsync(ct);

    public Task<PagedResult<GenreAverageRatingResponse>> GetAverageRatingsPerGenreAsync(
        PaginationParams pagination,
        CancellationToken ct = default) =>
        unitOfWork.Reports.GetAverageRatingsPerGenreAsync(pagination, ct);

    public async Task<IReadOnlyList<ActorActivityResponse>> GetMostActiveActorsAsync(CancellationToken ct = default) =>
        await unitOfWork.Reports.GetMostActiveActorsAsync(ct);

    public Task<PagedResult<CountryLongestMovieResponse>> GetLongestMoviesPerCountryAsync(
        PaginationParams pagination,
        CancellationToken ct = default) =>
        unitOfWork.Reports.GetLongestMoviesPerCountryAsync(pagination, ct);

    public async Task<IReadOnlyList<MovieReviewCountResponse>> GetMoviesWithMostReviewsAsync(CancellationToken ct = default) =>
        await unitOfWork.Reports.GetMoviesWithMostReviewsAsync(ct);

    public Task<PagedResult<GenrePopularityResponse>> GetPopularGenresAsync(
        PaginationParams pagination,
        CancellationToken ct = default) =>
        unitOfWork.Reports.GetPopularGenresAsync(pagination, ct);
}

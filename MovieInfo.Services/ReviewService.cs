using Microsoft.Extensions.Logging;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Service.Contracts;
using MovieInfo.Services.Logging;
using MovieInfo.Services.Mappings;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reviews;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;

public sealed class ReviewService(IUnitOfWork unitOfWork, ILogger<ReviewService> logger) : IReviewService
{
    public async Task<PagedResult<ReviewResponse>> GetMovieReviewsAsync(
        int movieId,
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        if (!await unitOfWork.Movies.ExistsAsync(movieId, ct))
        {
            throw new NotFoundException($"Movie with ID {movieId} was not found.");
        }

        var pagedReviews = await unitOfWork.Reviews.GetPagedByMovieIdAsync(movieId, pagination, ct);
        return pagedReviews.Map(review => review.ToResponse());
    }

    public async Task<ReviewResponse> CreateMovieReviewAsync(
        int movieId,
        CreateReviewRequest request,
        CancellationToken ct = default)
    {
        var movie = await unitOfWork.Movies.FindByIdAsync(movieId, ct)
            ?? throw new NotFoundException($"Movie with ID {movieId} was not found.");

        if (await unitOfWork.Reviews.ReviewerExistsAsync(movieId, request.ReviewerName, ct))
        {
            throw new ConflictException($"Reviewer '{request.ReviewerName.Trim()}' has already reviewed this movie.");
        }

        var isOlderThan20Years = (DateTime.UtcNow.Year - movie.Year) > 20;
        var maxReviews = isOlderThan20Years ? 5 : 10;

        var currentReviewCount = await unitOfWork.Reviews.CountByMovieIdAsync(movieId, ct);
        if (currentReviewCount >= maxReviews)
        {
            throw new BadRequestException(isOlderThan20Years
                ? "Movies older than 20 years can have at most 5 reviews."
                : "A movie can have at most 10 reviews.");
        }

        var review = request.ToEntity(movieId);
        unitOfWork.Reviews.Add(review);
        await unitOfWork.SaveChangesAsync(ct);

        logger.ReviewCreated(review.Id, movieId, review.ReviewerName);

        return review.ToResponse();
    }

    public async Task DeleteReviewAsync(int id, CancellationToken ct = default)
    {
        var review = await unitOfWork.Reviews.FindByIdAsync(id, ct)
            ?? throw new NotFoundException($"Review with ID {id} was not found.");

        unitOfWork.Reviews.Remove(review);
        await unitOfWork.SaveChangesAsync(ct);

        logger.ReviewDeleted(id);
    }
}

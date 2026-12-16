using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Reviews;

namespace MovieInfo.Services.Mappings;

public static class ReviewMappings
{
    public static ReviewResponse ToResponse(this Review review)
    {
        return new ReviewResponse(review.Id, review.ReviewerName, review.Comment, review.Rating);
    }

    public static Review ToEntity(this CreateReviewRequest request, int movieId)
    {
        return new Review
        {
            ReviewerName = request.ReviewerName.Trim(),
            Comment = request.Comment,
            Rating = request.Rating,
            MovieId = movieId
        };
    }
}

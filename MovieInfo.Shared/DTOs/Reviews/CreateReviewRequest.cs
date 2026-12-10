using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Reviews;

/// <summary>
/// Request payload for submitting a new movie review.
/// </summary>
/// <param name="ReviewerName" example="Jane Doe">The name of the person submitting the review (1 to 100 characters).</param>
/// <param name="Comment" example="A visually stunning mind-bending thriller with an unforgettable score.">The written review comment (1 to 2000 characters).</param>
/// <param name="Rating" example="5">The numeric score assigned to the movie (from 1 to 5).</param>
public record CreateReviewRequest(
    [Required, StringLength(100, MinimumLength = 1)] string ReviewerName,
    [Required, StringLength(2000, MinimumLength = 1)] string Comment,
    [Range(1, 5)] int Rating);

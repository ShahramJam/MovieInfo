namespace MovieInfo.Shared.DTOs.Reviews;

/// <summary>
/// Represents a user review returned by the API.
/// </summary>
/// <param name="Id" example="1">The unique identifier of the review.</param>
/// <param name="ReviewerName" example="Jane Doe">The name of the reviewer.</param>
/// <param name="Comment" example="A visually stunning mind-bending thriller with an unforgettable score.">The written review comment.</param>
/// <param name="Rating" example="5">The numeric score assigned to the movie (from 1 to 5).</param>
public record ReviewResponse(int Id, string ReviewerName, string Comment, int Rating);

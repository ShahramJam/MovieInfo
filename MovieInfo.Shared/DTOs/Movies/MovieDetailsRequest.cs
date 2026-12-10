using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Extended metadata payload for a movie's synopsis, language, and production budget.
/// </summary>
/// <param name="Synopsis" example="A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea.">A brief plot summary of the movie (up to 2000 characters).</param>
/// <param name="Language" example="English">The primary spoken language of the movie (up to 100 characters).</param>
/// <param name="Budget" example="160000000">The production budget of the movie.</param>
public record MovieDetailsRequest(
    [StringLength(2000)] string? Synopsis = null,
    [StringLength(100)] string? Language = null,
    decimal? Budget = null);

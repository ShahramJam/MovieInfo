using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Target model representing patchable extended movie details for JSON Patch (RFC 6902) operations.
/// </summary>
public sealed class PatchMovieDetailsDto
{
    /// <summary>
    /// A brief plot summary of the movie (up to 2000 characters).
    /// </summary>
    /// <example>A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea.</example>
    [StringLength(2000)]
    public string? Synopsis { get; set; }

    /// <summary>
    /// The primary spoken language of the movie (up to 100 characters).
    /// </summary>
    /// <example>English</example>
    [StringLength(100)]
    public string? Language { get; set; }

    /// <summary>
    /// The production budget of the movie.
    /// </summary>
    /// <example>160000000</example>
    public decimal Budget { get; set; }
}

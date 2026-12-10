using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

/// <summary>
/// Target model representing patchable fields on a movie for JSON Patch (RFC 6902) operations.
/// </summary>
public sealed class PatchMovieDto
{
    /// <summary>
    /// The release title of the movie (1 to 200 characters).
    /// </summary>
    /// <example>Inception</example>
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The four-digit release year of the movie (between 1888 and 2100).
    /// </summary>
    /// <example>2010</example>
    [Range(1888, 2100)]
    public int Year { get; set; }

    /// <summary>
    /// The runtime duration of the movie in minutes (between 1 and 1000).
    /// </summary>
    /// <example>148</example>
    [Range(1, 1000)]
    public int Duration { get; set; }

    /// <summary>
    /// Nested patchable extended metadata for the movie.
    /// </summary>
    public PatchMovieDetailsDto MovieDetails { get; set; } = new();
}

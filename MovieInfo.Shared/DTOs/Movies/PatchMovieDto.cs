using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

public sealed class PatchMovieDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; set; } = string.Empty;

    [Range(1888, 2100)]
    public int Year { get; set; }

    [Range(1, 1000)]
    public int Duration { get; set; }

    public PatchMovieDetailsDto MovieDetails { get; set; } = new();
}

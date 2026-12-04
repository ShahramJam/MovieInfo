using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Core.DTOs.Movies;

public sealed class PatchMovieDetailsDto
{
    [StringLength(2000)]
    public string? Synopsis { get; set; }

    [StringLength(100)]
    public string? Language { get; set; }

    public decimal Budget { get; set; }
}

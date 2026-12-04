using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Movies;

public record MovieDetailsRequest(
    [StringLength(2000)] string? Synopsis = null,
    [StringLength(100)] string? Language = null,
    decimal? Budget = null);

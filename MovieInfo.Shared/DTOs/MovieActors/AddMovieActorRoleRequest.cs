using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Core.DTOs.MovieActors;

public record AddMovieActorRoleRequest(
    [Required, StringLength(100, MinimumLength = 1)] string Role);

using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.MovieActors;

public record AddMovieActorRequest(
    [Range(1, int.MaxValue)] int ActorId,
    [Required, StringLength(100, MinimumLength = 1)] string Role);

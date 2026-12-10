using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.MovieActors;

/// <summary>
/// Request payload for specifying an actor's character role when assigning them to a movie via route IDs.
/// </summary>
/// <param name="Role" example="J. Robert Oppenheimer">The character role played by the actor in the movie (1 to 100 characters).</param>
public sealed record AddMovieActorRoleRequest(
    [property: Required, StringLength(100, MinimumLength = 1)] string Role);

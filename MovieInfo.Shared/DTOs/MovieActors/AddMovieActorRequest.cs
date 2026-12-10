using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.MovieActors;

/// <summary>
/// Request payload for assigning an existing actor and their character role to a movie.
/// </summary>
/// <param name="ActorId" example="1">The unique identifier of the actor to assign (must be greater than 0).</param>
/// <param name="Role" example="Dom Cobb">The character role played by the actor in the movie (1 to 100 characters).</param>
public sealed record AddMovieActorRequest(
    [property: Range(1, int.MaxValue)] int ActorId,
    [property: Required, StringLength(100, MinimumLength = 1)] string Role);

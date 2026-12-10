using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Actors;

/// <summary>
/// Request payload for creating a new actor.
/// </summary>
/// <param name="Name" example="Cillian Murphy">The full name of the actor (1 to 150 characters).</param>
/// <param name="BirthYear" example="1976">The four-digit birth year of the actor (between 1888 and 2100).</param>
public record CreateActorRequest(
    [Required, StringLength(150, MinimumLength = 1)] string Name,
    [Range(1888, 2100)] int BirthYear);

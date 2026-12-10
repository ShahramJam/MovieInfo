using System.Text.Json.Serialization;

namespace MovieInfo.Shared.DTOs.Actors;

/// <summary>
/// Represents an actor returned by the API.
/// </summary>
/// <param name="Id" example="1">The unique identifier of the actor.</param>
/// <param name="Name" example="Leonardo DiCaprio">The full name of the actor.</param>
/// <param name="BirthYear" example="1974">The four-digit birth year of the actor.</param>
/// <param name="Role" example="Dom Cobb">The character role played by the actor, when retrieved in the context of a specific movie.</param>
public record ActorResponse(
    int Id,
    string Name,
    int BirthYear,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Role = null);

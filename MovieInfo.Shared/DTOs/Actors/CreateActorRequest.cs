using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Actors;

public record CreateActorRequest(
    [Required, StringLength(150, MinimumLength = 1)] string Name,
    [Range(1888, 2100)] int BirthYear);

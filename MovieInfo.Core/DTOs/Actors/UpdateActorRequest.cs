using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Core.DTOs.Actors;

public record UpdateActorRequest(
    [Required, StringLength(150, MinimumLength = 1)] string Name,
    [Range(1888, 2100)] int BirthYear);

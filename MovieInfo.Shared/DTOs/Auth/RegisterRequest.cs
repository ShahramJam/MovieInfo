using System.ComponentModel.DataAnnotations;

namespace MovieInfo.Shared.DTOs.Auth;

public sealed record RegisterRequest(
    [Required, StringLength(100, MinimumLength = 3)] string Username,
    [Required, EmailAddress, StringLength(256)] string Email,
    [Required, StringLength(100, MinimumLength = 8)] string Password,
    [StringLength(100)] string? DisplayName = null);
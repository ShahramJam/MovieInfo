namespace MovieInfo.Shared.DTOs.Auth;

public sealed record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);

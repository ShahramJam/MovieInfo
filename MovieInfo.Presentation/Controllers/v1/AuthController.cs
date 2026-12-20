using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Auth;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

/// <summary>
/// Handles user authentication and JWT token generation.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/auth
[ApiController]
public class AuthController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Authenticates a user and issues a signed JWT access token.
    /// </summary>
    /// <param name="request">The login credentials.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the generated JWT access token and expiration timestamp.</response>
    /// <response code="401">The provided credentials are invalid.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<Ok<TokenResponse>> Login([FromBody] LoginRequest request, CancellationToken ct = default) =>
        TypedResults.Ok(await services.AuthService.LoginAsync(request, ct));

    /// <summary>
    /// Retrieves information about the currently authenticated user.
    /// </summary>
    /// <response code="200">Returns a confirmation message with the authenticated username.</response>
    /// <response code="401">A valid JWT Bearer token is required.</response>
    [HttpGet("me")]
    [Authorize]
    public Ok<CurrentUserResponse> GetCurrentUser()
    {
        var userName = User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
        return TypedResults.Ok(new CurrentUserResponse($"Grattis {userName}, du har nått en skyddad endpoint!"));
    }

    /// <summary>
    /// Registers a new user and issues a signed JWT access token.
    /// </summary>
    /// <param name="request">The registration details.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the generated JWT access token and expiration timestamp.</response>
    /// <response code="400">The provided registration details are invalid.</response>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<Created<TokenResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct = default)
    {
        var result = await services.AuthService.RegisterAsync(request, ct);
        return TypedResults.Created("/api/v1/auth/me", result);
    }

}

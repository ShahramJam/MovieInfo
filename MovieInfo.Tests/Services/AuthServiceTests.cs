using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MovieInfo.Core.Options;
using MovieInfo.Services;
using MovieInfo.Shared.DTOs.Auth;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MovieInfo.Tests.Services;

public sealed class AuthServiceTests
{
    private readonly JwtSettings _jwtSettings = new()
    {
        Secret = "MovieInfoUnitTestSecretKeyAtLeast32CharsLong!",
        Issuer = "MovieInfo-Test-Issuer",
        Audience = "MovieInfo-Test-Audience",
        ExpiresInMinutes = 30
    };

    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var options = Options.Create(_jwtSettings);
        _sut = new AuthService(options, NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsValidJwtTokenWithExpectedClaims()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new LoginRequest("admin", "Password123!");

        // Act
        var result = await _sut.LoginAsync(request, ct);

        // Assert
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));
        Assert.True(result.ExpiresAtUtc > DateTime.UtcNow.AddMinutes(25));

        var handler = new JwtSecurityTokenHandler();
        Assert.True(handler.CanReadToken(result.AccessToken));

        var jwt = handler.ReadJwtToken(result.AccessToken);
        Assert.Equal(_jwtSettings.Issuer, jwt.Issuer);
        Assert.Contains(_jwtSettings.Audience, jwt.Audiences);
        Assert.Equal("admin", jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal("Admin", jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Theory]
    [InlineData("wronguser", "Password123!")]
    [InlineData("admin", "WrongPassword")]
    [InlineData("", "")]
    public async Task LoginAsync_WithInvalidCredentials_ThrowsUnauthorizedAccessException(
        string username,
        string password)
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new LoginRequest(username, password);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _sut.LoginAsync(request, ct));
    }
}

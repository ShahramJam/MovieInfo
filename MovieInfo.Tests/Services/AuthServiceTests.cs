using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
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

    private readonly Mock<IIdentityService> _identityServiceMock = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var options = Options.Create(_jwtSettings);
        _sut = new AuthService(
            _identityServiceMock.Object,
            options,
            NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsValidJwtTokenWithExpectedClaims()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new LoginRequest("admin", "Password123!");
        var expectedUser = new IdentityUserInfo("user-1", "admin", "admin@movieinfo.local", ["Admin"]);

        _identityServiceMock
            .Setup(x => x.ValidateCredentialsAsync("admin", "Password123!", ct))
            .ReturnsAsync(expectedUser);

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
        Assert.Equal("user-1", jwt.Subject);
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
        _identityServiceMock
            .Setup(x => x.ValidateCredentialsAsync(username, password, ct))
            .ReturnsAsync((IdentityUserInfo?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _sut.LoginAsync(request, ct));
    }

    [Fact]
    public async Task RegisterAsync_WithValidRequest_CreatesUserAndReturnsToken()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new RegisterRequest("newuser", "newuser@movieinfo.local", "Password123!");
        var createdUser = new IdentityUserInfo("user-2", "newuser", "newuser@movieinfo.local", ["User"]);

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(request.Username, request.Email, request.Password, "User", ct))
            .ReturnsAsync(new IdentityOperationResult(true, []));

        _identityServiceMock
            .Setup(x => x.ValidateCredentialsAsync(request.Username, request.Password, ct))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _sut.RegisterAsync(request, ct);

        // Assert
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.AccessToken));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.AccessToken);
        Assert.Equal("newuser", jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal("User", jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public async Task RegisterAsync_WhenIdentityCreationFails_ThrowsBadRequestException()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new RegisterRequest("existing", "existing@movieinfo.local", "Password123!");

        _identityServiceMock
            .Setup(x => x.CreateUserAsync(request.Username, request.Email, request.Password, "User", ct))
            .ReturnsAsync(new IdentityOperationResult(false, ["Username 'existing' is already taken."]));

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => _sut.RegisterAsync(request, ct));
        Assert.Contains("already taken", ex.Message);
    }
}

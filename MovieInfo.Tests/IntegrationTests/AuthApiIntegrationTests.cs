using Microsoft.AspNetCore.Mvc;
using MovieInfo.Shared.DTOs.Auth;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace MovieInfo.Tests.IntegrationTests;

public sealed class AuthApiIntegrationTests : IAsyncLifetime
{
    private readonly MovieInfoWebApplicationFactory _factory = new();
    private HttpClient _client = null!;

    public async ValueTask InitializeAsync()
    {
        await _factory.InitializeDatabaseAsync();
        _client = _factory.CreateClient();
    }

    public async ValueTask DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task Login_WithValidCredentials_Returns200OkWithJwtToken()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new LoginRequest("admin", "Password123!");

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(ct);
        Assert.NotNull(tokenResponse);
        Assert.False(string.IsNullOrWhiteSpace(tokenResponse.AccessToken));
        Assert.True(tokenResponse.ExpiresAtUtc > System.DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_Returns401UnauthorizedWithProblemDetails()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new LoginRequest("admin", "WrongPassword!");

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.NotNull(problem);
        Assert.Equal(401, problem.Status);
    }

    [Fact]
    public async Task GetCurrentUser_WithoutToken_Returns401Unauthorized()
    {
        var ct = TestContext.Current.CancellationToken;

        // Act
        var response = await _client.GetAsync("/api/v1/auth/me", ct);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetCurrentUser_WithValidToken_Returns200OkWithUserGreeting()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest("admin", "Password123!"),
            ct);
        loginResponse.EnsureSuccessStatusCode();

        var tokenResponse = await loginResponse.Content.ReadFromJsonAsync<TokenResponse>(ct);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokenResponse!.AccessToken);

        // Act
        var response = await _client.GetAsync("/api/v1/auth/me", ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<CurrentUserResponse>(ct);
        Assert.NotNull(result);
        Assert.Contains("admin", result.Message);
    }
}

using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Auth;
using MovieInfo.Shared.DTOs.Paging;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests.IntegrationTests;

public sealed class ActorsApiIntegrationTests : IAsyncLifetime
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

    private async Task AuthenticateAsync(string username, string password, CancellationToken ct)
    {
        var loginResponse = await _client.PostAsJsonAsync(
            "/api/v1/auth/login",
            new LoginRequest(username, password),
            ct);

        loginResponse.EnsureSuccessStatusCode();

        var tokenResponse = await loginResponse.Content.ReadFromJsonAsync<TokenResponse>(ct);
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokenResponse!.AccessToken);
    }

    [Fact]
    public async Task GetActors_WithoutToken_Returns200OkWithPagedActors()
    {
        var ct = TestContext.Current.CancellationToken;

        // Act
        var response = await _client.GetAsync("/api/v1/actors?page=1&pageSize=5", ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<ActorResponse>>(ct);
        Assert.NotNull(result);
        Assert.Equal(5, result.Data.Count);
    }

    [Fact]
    public async Task CreateActor_WithoutToken_Returns401Unauthorized()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new CreateActorRequest("New Actor", 1990);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/actors", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateActor_WithNonAdminUserToken_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Arrange
        var request = new CreateActorRequest("Forbidden Actor", 1990);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/actors", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateActor_WithAdminToken_Returns201Created()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Arrange
        var request = new CreateActorRequest("Mads Mikkelsen", 1965);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/actors", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ActorResponse>(ct);
        Assert.NotNull(created);
        Assert.Equal("Mads Mikkelsen", created.Name);
        Assert.Equal(1965, created.BirthYear);
    }

    [Fact]
    public async Task UpdateActor_WithNonAdminUserToken_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Arrange
        var request = new UpdateActorRequest("Updated Name", 1958);

        // Act
        var response = await _client.PutAsJsonAsync("/api/v1/actors/1", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateActor_WithAdminToken_Returns204NoContent()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Arrange
        var request = new UpdateActorRequest("Tim Robbins Updated", 1958);

        // Act
        var response = await _client.PutAsJsonAsync("/api/v1/actors/1", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}

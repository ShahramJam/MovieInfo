using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using MovieInfo.Core.Interfaces;
using MovieInfo.Shared.DTOs.Auth;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests.IntegrationTests;

public sealed class MoviesApiIntegrationTests : IAsyncLifetime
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
    public async Task GetMovies_WithPagination_ReturnsPagedResultAndMetadata()
    {
        var ct = TestContext.Current.CancellationToken;

        // Act
        var response = await _client.GetAsync("/api/v1/movies?page=1&pageSize=5", ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<MovieResponse>>(ct);
        Assert.NotNull(result);
        Assert.Equal(5, result.Data.Count);
        Assert.Equal(1, result.Meta.CurrentPage);
        Assert.Equal(5, result.Meta.PageSize);
        Assert.True(result.Meta.TotalItems >= 20);
    }

    [Fact]
    public async Task CreateMovie_WithoutToken_Returns401Unauthorized()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new CreateMovieRequest(
            Title: "Unauthorized Movie",
            Year: 2024,
            Duration: 120,
            DirectorId: 1,
            CountryId: 1,
            GenreIds: [1]);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateMovie_WithNonAdminUserToken_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Arrange
        var request = new CreateMovieRequest(
            Title: "Forbidden Movie",
            Year: 2024,
            Duration: 120,
            DirectorId: 1,
            CountryId: 1,
            GenreIds: [1]);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMovie_WithNonAdminUserToken_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Act
        var response = await _client.DeleteAsync("/api/v1/movies/1", ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMovie_WithAdminMissingCanDeleteMoviesClaim_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange: Create an Admin user without the CanDeleteMovies = "true" claim
        using (var scope = _factory.Services.CreateScope())
        {
            var identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();
            var createResult = await identityService.CreateUserAsync(
                userName: "limitedadmin",
                email: "limitedadmin@movieinfo.local",
                password: "Password123!",
                role: "Admin",
                ct: ct);

            Assert.True(createResult.Succeeded);
        }

        await AuthenticateAsync("limitedadmin", "Password123!", ct);

        // Act
        var response = await _client.DeleteAsync("/api/v1/movies/1", ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteMovie_WithAdminHavingCanDeleteMoviesClaim_Returns204NoContent()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Act
        var response = await _client.DeleteAsync("/api/v1/movies/1", ct);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task CreateMovie_WhenTitleAlreadyExists_Returns409ConflictWithProblemDetails()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Arrange ("The Matrix" is seeded by DbSeeder)
        var request = new CreateMovieRequest(
            Title: "The Matrix",
            Year: 1999,
            Duration: 136,
            DirectorId: 1,
            CountryId: 1,
            GenreIds: [1]);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.NotNull(problem);
        Assert.Equal(409, problem.Status);
        Assert.Equal("Conflict", problem.Title);
    }

    [Fact]
    public async Task GetMovie_WhenIdDoesNotExist_Returns404NotFoundWithProblemDetails()
    {
        var ct = TestContext.Current.CancellationToken;

        // Act
        var response = await _client.GetAsync("/api/v1/movies/999999", ct);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>(ct);
        Assert.NotNull(problem);
        Assert.Equal(404, problem.Status);
        Assert.Equal("Resource Not Found", problem.Title);
    }

    [Fact]
    public async Task PatchMovie_WithValidJsonPatchDocument_UpdatesMovieAndDetails()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Arrange
        var patchJson = """
        [
          { "op": "replace", "path": "/title", "value": "The Shawshank Redemption (Patched)" },
          { "op": "replace", "path": "/movieDetails/budget", "value": 35000000 }
        ]
        """;
        using var content = new StringContent(patchJson, Encoding.UTF8, "application/json-patch+json");

        // Act
        var patchResponse = await _client.PatchAsync("/api/v1/movies/1", content, ct);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, patchResponse.StatusCode);

        var updatedDetails = await _client.GetFromJsonAsync<MovieDetailResponse>("/api/v1/movies/1/details", ct);
        Assert.NotNull(updatedDetails);
        Assert.Equal("The Shawshank Redemption (Patched)", updatedDetails.Title);
        Assert.Equal(35_000_000m, updatedDetails.MovieDetails?.Budget);
    }

    [Fact]
    public async Task GetMovies_WithUnsupportedAcceptHeader_Returns406NotAcceptable()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/movies");
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

        // Act
        var response = await _client.SendAsync(request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }
}

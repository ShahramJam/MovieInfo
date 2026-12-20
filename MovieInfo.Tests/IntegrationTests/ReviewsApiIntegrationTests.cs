using MovieInfo.Shared.DTOs.Auth;
using MovieInfo.Shared.DTOs.Paging;
using MovieInfo.Shared.DTOs.Reviews;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests.IntegrationTests;

public sealed class ReviewsApiIntegrationTests : IAsyncLifetime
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
    public async Task GetMovieReviews_WithoutToken_Returns200OkWithPagedReviews()
    {
        var ct = TestContext.Current.CancellationToken;

        // Act
        var response = await _client.GetAsync("/api/v1/movies/1/reviews?page=1&pageSize=5", ct);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<ReviewResponse>>(ct);
        Assert.NotNull(result);
        Assert.NotEmpty(result.Data);
    }

    [Fact]
    public async Task CreateMovieReview_WithoutToken_Returns401Unauthorized()
    {
        var ct = TestContext.Current.CancellationToken;

        // Arrange
        var request = new CreateReviewRequest("Anonymous", "Great movie!", 5);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies/1/reviews", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateMovieReview_WithRegularUserToken_Returns201Created()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Arrange
        var request = new CreateReviewRequest("StandardUser", "Really enjoyed this classic.", 5);

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/movies/1/reviews", request, ct);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ReviewResponse>(ct);
        Assert.NotNull(created);
        Assert.Equal("StandardUser", created.ReviewerName);
        Assert.Equal(5, created.Rating);
    }

    [Fact]
    public async Task DeleteReview_WithNonAdminUserToken_Returns403Forbidden()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("user", "Password123!", ct);

        // Act
        var response = await _client.DeleteAsync("/api/v1/reviews/1", ct);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteReview_WithAdminToken_Returns204NoContent()
    {
        var ct = TestContext.Current.CancellationToken;
        await AuthenticateAsync("admin", "Password123!", ct);

        // Act
        var response = await _client.DeleteAsync("/api/v1/reviews/1", ct);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}

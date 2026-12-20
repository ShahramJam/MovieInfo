# MovieInfo (.NET 10 Clean Architecture) — Implementation Summary

This document summarizes the **High-Performance Structured Logging (`[LoggerMessage]`)**, **JWT Authentication**, **Scalar/OpenAPI Bearer Integration**, and **Automated Testing** implemented across the `MovieInfo` solution.

---

## 1. Architecture Overview

- **`MovieInfo.Core`:** Domain entities, repository/UnitOfWork interfaces, strongly-typed options (`JwtSettings`), and custom `ApiException` hierarchy (`BadRequestException`, `NotFoundException`, `ConflictException`).
- **`MovieInfo.Shared`:** Request/Response DTOs (`AuthDtos`, `MovieDtos`, `ActorDtos`, `ReviewDtos`) and pagination models.
- **`MovieInfo.Service.Contracts` & `MovieInfo.Services`:** Business logic services (`MovieService`, `ActorService`, `ReviewService`, `ReportService`, `AuthService`), `ServiceManager` with `Lazy<T>` resolution, and zero-allocation `[LoggerMessage]` source generators (`Log.cs`).
- **`MovieInfo.Presentation`:** Versioned API controllers (`v1`, `v2`) using `TypedResults` (`Ok<T>`, `CreatedAtRoute<T>`, `NoContent`), depending strictly on `IServiceManager`.
- **`MovieInfo.API`:** Composition root (`Program.cs`), modular DI extensions (`Extensions/DI`), `GlobalExceptionHandler` (`IExceptionHandler`), `ReviewCleanupBackgroundService`, `AcceptHeaderMiddleware`, and Scalar + OpenAPI configuration.
- **`MovieInfo.Tests`:** Unit tests, architectural boundary tests (`ArchitectureTests`), and `WebApplicationFactory` integration tests.

---

## 2. Zero-Allocation Structured Logging (`[LoggerMessage]`)

### `MovieInfo.Services/Logging/Log.cs`
Centralized source-generated logging methods grouped by Event ID ranges (`1000s` Actors, `2000s` Movies, `3000s` Reviews, `6000s` Auth):

```csharp
using Microsoft.Extensions.Logging;

namespace MovieInfo.Services.Logging;

internal static partial class Log
{
    // --- Actor Events (1000 - 1999) ---
    [LoggerMessage(EventId = 1001, Level = LogLevel.Information, Message = "Created actor '{ActorName}' with ID {ActorId}")]
    public static partial void ActorCreated(this ILogger logger, string actorName, int actorId);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Updated actor with ID {ActorId}")]
    public static partial void ActorUpdated(this ILogger logger, int actorId);

    // --- Movie Events (2000 - 2999) ---
    [LoggerMessage(EventId = 2001, Level = LogLevel.Information, Message = "Created movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MovieCreated(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(EventId = 2002, Level = LogLevel.Information, Message = "Updated movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MovieUpdated(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(EventId = 2003, Level = LogLevel.Information, Message = "Patched movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MoviePatched(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(EventId = 2004, Level = LogLevel.Information, Message = "Deleted movie with ID {MovieId}")]
    public static partial void MovieDeleted(this ILogger logger, int movieId);

    [LoggerMessage(EventId = 2005, Level = LogLevel.Information, Message = "Associated actor ID {ActorId} with movie ID {MovieId}")]
    public static partial void ActorAddedToMovie(this ILogger logger, int actorId, int movieId);

    [LoggerMessage(EventId = 2006, Level = LogLevel.Debug, Message = "Fetching movies with query parameters: PageNumber={PageNumber}, PageSize={PageSize}")]
    public static partial void FetchingMovies(this ILogger logger, int pageNumber, int pageSize);

    // --- Review Events (3000 - 3999) ---
    [LoggerMessage(EventId = 3001, Level = LogLevel.Information, Message = "Created review ID {ReviewId} for movie ID {MovieId} by '{ReviewerName}'")]
    public static partial void ReviewCreated(this ILogger logger, int reviewId, int movieId, string reviewerName);

    [LoggerMessage(EventId = 3002, Level = LogLevel.Information, Message = "Deleted review with ID {ReviewId}")]
    public static partial void ReviewDeleted(this ILogger logger, int reviewId);

    // --- Auth Events (6000 - 6999) ---
    [LoggerMessage(EventId = 6001, Level = LogLevel.Warning, Message = "Failed login attempt for user '{Username}'")]
    public static partial void LoginFailed(this ILogger logger, string username);

    [LoggerMessage(EventId = 6002, Level = LogLevel.Information, Message = "Issued JWT token for user '{Username}'")]
    public static partial void TokenIssued(this ILogger logger, string username);
}
```

### `MovieInfo.API/Infrastructure/Logging/ApiLog.cs`
API-layer source-generated logging (`3500s` Middleware, `4000s` Background Service, `5000s` Exception Handling & Startup):

```csharp
using Microsoft.Extensions.Logging;
using System;

namespace MovieInfo.API.Infrastructure.Logging;

internal static partial class ApiLog
{
    [LoggerMessage(EventId = 3501, Level = LogLevel.Warning, Message = "Rejected request to {Method} {Path} due to unsupported Accept header: {AcceptHeader}")]
    public static partial void UnsupportedAcceptHeader(this ILogger logger, string method, string path, string acceptHeader);

    [LoggerMessage(EventId = 4001, Level = LogLevel.Information, Message = "Removed {RemovedCount} excess reviews from {MovieCount} movies older than 20 years.")]
    public static partial void ExcessReviewsRemoved(this ILogger logger, int removedCount, int movieCount);

    [LoggerMessage(EventId = 4002, Level = LogLevel.Error, Message = "An error occurred while cleaning up reviews for movies older than 20 years.")]
    public static partial void ReviewCleanupFailed(this ILogger logger, Exception exception);

    [LoggerMessage(EventId = 5001, Level = LogLevel.Warning, Message = "Handled API exception: {ExceptionType} - {Message}")]
    public static partial void HandledApiException(this ILogger logger, string exceptionType, string message);

    [LoggerMessage(EventId = 5002, Level = LogLevel.Error, Message = "Unhandled exception occurred: {Message}")]
    public static partial void UnhandledException(this ILogger logger, Exception exception, string message);

    [LoggerMessage(EventId = 5003, Level = LogLevel.Information, Message = "MovieInfo API starting in environment: {EnvironmentName}")]
    public static partial void ApplicationStarting(this ILogger logger, string environmentName);
}
```

### `appsettings.Development.json`
Enable `Debug` level specifically for `MovieInfo` namespaces during development:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "MovieInfo": "Debug"
    }
  }
}
```

> **Tip (Analyzer CA1873):** Avoid evaluating property getters or `.Trim()` inside log calls unless guarded with `if (logger.IsEnabled(LogLevel.Information))`.

---

## 3. JWT Authentication & Authorization

### Strongly-Typed Options (`MovieInfo.Core/Options/JwtSettings.cs`)
```csharp
namespace MovieInfo.Core.Options;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Secret { get; init; } = string.Empty;
    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public int ExpiresInMinutes { get; init; } = 60;
}
```

### DI Configuration (`MovieInfo.API/Extensions/DI/AuthenticationExtensions.cs`)
```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MovieInfo.Core.Options;
using System;
using System.Text;

namespace MovieInfo.API.Extensions.DI;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection(JwtSettings.SectionName);

        services.AddOptions<JwtSettings>()
            .Bind(jwtSection)
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.Secret)
                            && Encoding.UTF8.GetByteCount(settings.Secret) >= 32,
                "JwtSettings:Secret must be at least 32 bytes (256 bits) long.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "JwtSettings:Issuer must be configured.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "JwtSettings:Audience must be configured.")
            .ValidateOnStart();

        var jwtSettings = jwtSection.Get<JwtSettings>()
            ?? throw new InvalidOperationException($"Configuration section '{JwtSettings.SectionName}' not found.");

        var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(key)
            };
        });

        services.AddAuthorization();

        return services;
    }
}
```

### Auth DTOs & Controller (`TypedResults`)
- **`MovieInfo.Shared/DTOs/Auth/AuthDtos.cs`:**
  ```csharp
  namespace MovieInfo.Shared.DTOs.Auth;

  public sealed record LoginRequest(string Username, string Password);
  public sealed record TokenResponse(string AccessToken, DateTime ExpiresAtUtc);
  public sealed record CurrentUserResponse(string Message);
  ```
- **`AuthController`:** Uses `IServiceManager` (preserving `ArchitectureTests`), `[AllowAnonymous]` on `POST /api/v1/auth/login`, and `[Authorize]` on `GET /api/v1/auth/me`.
- **Protected Write Endpoints:** `[Authorize]` is applied to mutating actions (`POST`, `PUT`, `PATCH`, `DELETE`) in `MoviesController`, `ActorsController`, and `ReviewsController`, while `GET` endpoints remain public.

---

## 4. Scalar & OpenAPI Bearer Integration

In `MovieInfo.API/Extensions/DI/ApiVersioningExtensions.cs`:
1. **Document Transformer:** Registers `SecuritySchemes["Bearer"]` (`Type = SecuritySchemeType.Http`, `Scheme = "bearer"`, `BearerFormat = "JWT"`).
2. **Operation Transformer:** Checks `IAuthorizeData` (and `!IAllowAnonymous`) to add `401 Unauthorized` responses and attach `new OpenApiSecuritySchemeReference("Bearer", context.Document)`.
3. **Scalar UI:** Calls `.AddPreferredSecuritySchemes("Bearer")` and `.EnablePersistentAuthentication()` so tokens persist across requests and refreshes.

---

## 5. Testing Summary (`MovieInfo.Tests`)

- **Unit Tests (`MovieServiceTests`, `ReviewServiceTests`, `AuthServiceTests`):** Pass `NullLogger<T>.Instance` into service constructors; verify JWT claim generation (`ClaimTypes.Name`, `ClaimTypes.Role`, `Issuer`, `Audience`) and `UnauthorizedAccessException` on invalid credentials.
- **Integration Tests (`MoviesApiIntegrationTests`, `AuthApiIntegrationTests`):** Uses `MovieInfoWebApplicationFactory` with EF Core `InMemoryDatabase` and `DbSeeder`; authenticates write requests via `/api/v1/auth/login` and verifies `401 Unauthorized` when tokens are omitted.

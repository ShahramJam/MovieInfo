# MovieInfo (.NET 10) — Clean Architecture, Logging, Identity & JWT Implementation Summary

## 1. Architectural Overview

The **MovieInfo** solution follows a Clean / Onion Architecture across layered projects:

* **`MovieInfo.Shared`**: Data Transfer Objects (DTOs), query/pagination parameters, and shared request/response records (`AuthDtos`, `MovieDtos`, `ActorDtos`, `ReviewDtos`, `ReportDtos`).
* **`MovieInfo.Core`**: Domain entities (`Movie`, `Actor`, `Review`, `Director`, `Country`, `Genre`, `MovieDetails`, `MovieActor`), repository & Identity abstractions (`IUnitOfWork`, `IIdentityService`), `JwtSettings` options, and custom domain exceptions (`NotFoundException`, `BadRequestException`, `ConflictException`). Zero outer-layer dependencies.
* **`MovieInfo.Service.Contracts`**: Application service interfaces (`IServiceManager`, `IMovieService`, `IActorService`, `IReviewService`, `IReportService`, `IAuthService`).
* **`MovieInfo.Services`**: Business logic implementations (`MovieService`, `ActorService`, `ReviewService`, `ReportService`, `AuthService`) using `IUnitOfWork`, `IIdentityService`, and zero-allocation `[LoggerMessage]` source generators (`Log.cs`).
* **`MovieInfo.Data`**: EF Core persistence (`MovieInfoDbContext : IdentityDbContext<ApplicationUser>`), `ApplicationUser`, `IdentityService` (`UserManager<ApplicationUser>` / `RoleManager<IdentityRole>`), repository implementations, `UnitOfWork`, and `DbSeeder`.
* **`MovieInfo.Presentation`**: Versioned REST controllers (`v1` / `v2`) returning strongly-typed `TypedResults`, assembly-level `MovieInfoApiConventions`, and role-based `[Authorize]` policies. Controllers depend **strictly** on `IServiceManager`.
* **`MovieInfo.API`**: Composition root (`Program.cs`), modular DI extensions (`PersistenceExtensions`, `ServiceExtensions`, `AuthenticationExtensions`, `ApiVersioningExtensions`, `SeedDataExtensions`, `LazyRegistrationExtensions`), `GlobalExceptionHandler` (`IExceptionHandler`), `AcceptHeaderMiddleware`, and `ReviewCleanupBackgroundService`.
* **`MovieInfo.Tests`**: Architectural boundary tests (`ArchitectureTests`), unit tests (`MovieServiceTests`, `ReviewServiceTests`, `AuthServiceTests`, `GlobalExceptionHandlerTests`), and end-to-end integration tests (`MoviesApiIntegrationTests`, `AuthApiIntegrationTests`) powered by `MovieInfoWebApplicationFactory`.

---

## 2. High-Performance Logging (`[LoggerMessage]`)

To achieve zero-allocation structured logging and eliminate `CA1873` warnings:

* **`MovieInfo.Services/Logging/Log.cs`**: Centralizes source-generated `partial` extension methods on `ILogger` grouped by Event ID ranges:
  * `1000–1999`: Actor events (`ActorCreated`, `ActorUpdated`)
  * `2000–2999`: Movie events (`MovieCreated`, `MovieUpdated`, `MoviePatched`, `MovieDeleted`, `ActorAddedToMovie`, `FetchingMovies`, `FetchingMovieById`)
  * `3000–3999`: Review events (`ReviewCreated`, `ReviewDeleted`)
  * `6000–6999`: Authentication events (`LoginFailed`, `TokenIssued`)
* **`MovieInfo.API/Infrastructure/Logging/ApiLog.cs`**: Centralizes API infrastructure events:
  * `3500–3999`: Middleware events (`UnsupportedAcceptHeader`)
  * `4000–4999`: Background worker events (`ExcessReviewsRemoved`, `ReviewCleanupFailed`)
  * `5000–5999`: Exception & lifecycle events (`HandledApiException`, `UnhandledException`, `ApplicationStarting`)
* **Environment Log Levels**: `appsettings.Development.json` sets `"MovieInfo": "Debug"` while keeping `"Default": "Information"` in `appsettings.json`.

---

## 3. ASP.NET Core Identity & Database Seeding

User accounts, roles, and password hashes are persisted in SQL Server via ASP.NET Core Identity while keeping `MovieInfo.Core` persistence-ignorant:

* **`MovieInfo.Core/Interfaces/IIdentityService.cs`**: Defines `CreateUserAsync`, `ValidateCredentialsAsync`, `FindByIdAsync`, `IdentityUserInfo`, and `IdentityOperationResult`.
* **`MovieInfo.Data/Identity/ApplicationUser.cs`**: Extends `IdentityUser` with `public string? DisplayName { get; set; }`.
* **`MovieInfo.Data/Context/MovieInfoDbContext.cs`**: Inherits from `IdentityDbContext<ApplicationUser>` to map `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, and related Identity tables.
* **`MovieInfo.Data/Identity/IdentityService.cs`**: Wraps `UserManager<ApplicationUser>` and `RoleManager<IdentityRole>` to create users, ensure roles exist, assign roles, and verify passwords.
* **`MovieInfo.API/Extensions/DI/PersistenceExtensions.cs`**: Registers `AddIdentityCore<ApplicationUser>()`, `AddRoles<IdentityRole>()`, `AddEntityFrameworkStores<MovieInfoDbContext>()`, and `AddScoped<IIdentityService, IdentityService>()`.
* **`MovieInfo.API/Extensions/DI/SeedDataExtensions.cs`**: Runs `MigrateAsync` at startup and idempotently seeds two default accounts:
  * **Admin:** `admin` (`admin@movieinfo.local` / `Password123!`, role `"Admin"`)
  * **User:** `user` (`user@movieinfo.local` / `Password123!`, role `"User"`)

---

## 4. JWT Authentication & Role-Based Authorization

* **Configuration (`JwtSettings`)**: Bound via `IOptions<JwtSettings>` and validated at startup with `ValidateOnStart()` (enforcing a 32+ byte signing secret, issuer, and audience).
* **Authentication Pipeline (`AuthenticationExtensions.cs`)**: Configures `JwtBearerDefaults.AuthenticationScheme` validating `Issuer`, `Audience`, `Lifetime`, and `IssuerSigningKey`.
* **Auth Endpoints (`AuthController.cs`)**:
  * `POST /api/v1/auth/register` (`[AllowAnonymous]`): Registers a new user with the `"User"` role and returns `201 Created` with `TokenResponse`.
  * `POST /api/v1/auth/login` (`[AllowAnonymous]`): Validates credentials and issues a signed JWT containing `Sub`, `NameIdentifier`, `Name`, `Email`, `Jti`, and `Role` claims.
  * `GET /api/v1/auth/me` (`[Authorize]`): Returns `CurrentUserResponse` for any authenticated user.
* **Endpoint Authorization Matrix**:
  * **Public (`GET`)**: `MoviesController`, `ActorsController`, `ReviewsController`, and `ReportsController` allow anonymous read access.
  * **Authenticated Users (`[Authorize]`)**: `POST /api/v1/movies/{movieId}/reviews` allows any logged-in `"User"` or `"Admin"` to submit reviews.
  * **Administrators Only (`[Authorize(Roles = "Admin")]`)**:
    * `MoviesController`: `CreateMovie` (`POST`), `UpdateMovie` (`PUT`), `PatchMovie` (`PATCH`), `DeleteMovie` (`DELETE`), and both `AddActorToMovie` (`POST`) endpoints.
    * `ActorsController`: `CreateActor` (`POST`) and `UpdateActor` (`PUT`).
    * `ReviewsController`: `DeleteReview` (`DELETE`).

---

## 5. OpenAPI, Assembly Conventions & Scalar Integration

* **Assembly-Level Conventions (`MovieInfoApiConventions.cs`)**: Applies `[assembly: ApiConventionType(typeof(MovieInfoApiConventions))]` across `MovieInfo.Presentation` so standard `400`, `404`, and `409` `ProblemDetails` responses are automatically inferred by action prefix.
* **Scalar UI (`ApiVersioningExtensions.cs`)**:
  * Registers the `Bearer` HTTP JWT security scheme in OpenAPI `Components.SecuritySchemes`.
  * Operation transformer inspects `IAuthorizeData` (and `IAllowAnonymous`) to attach `401 Unauthorized` responses and the `Bearer` security requirement to protected endpoints.
  * Enables `.AddPreferredSecuritySchemes("Bearer")` and `.EnablePersistentAuthentication()` so tokens persist across browser refreshes.

---

## 6. Automated Test Suite (`MovieInfo.Tests`)

* **`ArchitectureTests.cs`**: Verifies forbidden project references, ensures controllers depend strictly on `IServiceManager`, and isolates `Core`, `Services`, `Data`, and `Presentation`.
* **Unit Tests**:
  * `AuthServiceTests.cs`: Tests `LoginAsync` and `RegisterAsync` JWT claims, invalid login `UnauthorizedAccessException`, and duplicate registration `BadRequestException`.
  * `MovieServiceTests.cs`, `ReviewServiceTests.cs`, `GlobalExceptionHandlerTests.cs`: Use `NullLogger<T>.Instance` and `Moq` to verify domain rules and HTTP status code mappings.
* **Integration Tests (`MovieInfoWebApplicationFactory.cs`)**:
  * Uses an isolated EF Core `InMemoryDatabase` seeded with `DbSeeder` plus both `"admin"` and `"user"` Identity accounts.
  * `AuthApiIntegrationTests.cs`: Verifies `/login` (`200` / `401`) and `/me` (`401` / `200`).
  * `MoviesApiIntegrationTests.cs`: Verifies public `GET` pagination, unauthenticated `401 Unauthorized`, non-admin `"User"` `403 Forbidden` on `POST` and `DELETE`, and `"Admin"` `409 Conflict` / `204 No Content` flows.

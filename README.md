# MovieInfo API (.NET 10)

A production-structured RESTful Web API built with **.NET 10**, **Clean / Onion Architecture**, **Entity Framework Core**, **ASP.NET Core Identity**, **JWT Bearer Authentication**, and **Scalar OpenAPI**.

---

## Architecture Overview

The solution enforces strict dependency inversion and separation of concerns across modular class libraries (verified automatically by `ArchitectureTests`):

```text
MovieInfo/
├── MovieInfo.Shared              # DTOs, pagination/query params, Auth constants & policies
├── MovieInfo.Core                # Domain models, repository & Identity interfaces, exceptions
├── MovieInfo.Service.Contracts   # Application service interfaces (IServiceManager, etc.)
├── MovieInfo.Services            # Business logic, domain validation, [LoggerMessage] logs
├── MovieInfo.Data                # EF Core DbContext, IdentityUser/Role stores, repositories, seeders
├── MovieInfo.Presentation        # Versioned API controllers (v1/v2), assembly-level conventions
├── MovieInfo.API                 # Composition root, DI extensions, middleware, Scalar UI
└── MovieInfo.Tests               # Architecture, unit, and WebApplicationFactory integration tests
```

### Key Architectural Highlights
* **Clean Layer Isolation**: `MovieInfo.Core` has zero outer-layer dependencies; `MovieInfo.Presentation` communicates strictly through `IServiceManager` and never touches EF Core or `IUnitOfWork`.
* **ASP.NET Core Identity + JWT**: Uses `IdentityDbContext<ApplicationUser>` in `MovieInfo.Data` behind an `IIdentityService` abstraction in `Core`, issuing signed JWTs with role and custom permission claims.
* **Role- & Policy-Based Authorization**: Combines role checks (`[Authorize(Roles = "Admin")]`) with fine-grained claims policies (`[Authorize(Policy = "CanDeleteMovies")]`).
* **Zero-Allocation Structured Logging**: Uses compile-time `[LoggerMessage]` source generators (`Log.cs` & `ApiLog.cs`) with structured Event IDs and `CA1873` compliance.
* **Centralized Error Handling (`RFC 9457`)**: Maps domain exceptions (`NotFoundException`, `BadRequestException`, `ConflictException`, `UnauthorizedAccessException`) to standardized `ProblemDetails` responses via `IExceptionHandler`.
* **Background Processing**: Includes `ReviewCleanupBackgroundService` (`PeriodicTimer`) to enforce review retention rules on older movies.

---

## Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* SQL Server (LocalDB or full SQL Server instance)

### 1. Configure Connection String & JWT Settings
Update `MovieInfo.API/appsettings.json` (or configure via `dotnet user-secrets` in `MovieInfo.API`):

```bash
cd MovieInfo.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MovieInfoDb" "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet user-secrets set "JwtSettings:Secret" "MovieInfoSuperSecretJwtKeyMinimum32CharsLong!"
dotnet user-secrets set "JwtSettings:Issuer" "MovieInfo-API"
dotnet user-secrets set "JwtSettings:Audience" "MovieInfo-Clients"
```

### 2. Apply EF Core Migrations & Run
At startup, `SeedDataExtensions` automatically applies pending migrations and seeds movies, actors, directors, reviews, roles, and default user accounts:

```bash
dotnet run --project MovieInfo.API
```

*(To create or update migrations manually)*:
```bash
dotnet ef migrations add InitialIdentity --project MovieInfo.Data --startup-project MovieInfo.API
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
```

---

## Seeded Accounts

The database seeder creates two test accounts automatically at startup:

| Username | Email | Password | Role | Claims |
| :--- | :--- | :--- | :--- | :--- |
| `admin` | `admin@movieinfo.local` | `Password123!` | `Admin` | `CanDeleteMovies = "true"` |
| `user` | `user@movieinfo.local` | `Password123!` | `User` | *None* |

---

## Interactive API Documentation (Scalar)

Once running in `Development`, open the interactive Scalar API reference in your browser:

* **Scalar UI (v1):** `https://localhost:<port>/scalar/v1`
* **Raw OpenAPI Spec (v1):** `https://localhost:<port>/openapi/v1.json`

### Authenticating in Scalar
1. Expand **Auth** -> **`POST /api/v1/auth/login`** and send:
   ```json
   {
     "username": "admin",
     "password": "Password123!"
   }
   ```
2. Copy the returned `accessToken`.
3. Scroll to the top **Authentication** section in Scalar, select **Bearer**, and paste the token.
4. Persistent authentication is enabled—Scalar saves the token across requests and browser refreshes.

---

## API Endpoints & Authorization Matrix

All endpoints support URL segment versioning (`/api/v1/...`) and header versioning (`X-Api-Version: 1.0`).

### Authentication (`/api/v1/auth`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/register` | Public (`[AllowAnonymous]`) | Registers a new user (`"User"` role) and returns a JWT |
| `POST` | `/api/v1/auth/login` | Public (`[AllowAnonymous]`) | Authenticates credentials and returns a JWT |
| `GET` | `/api/v1/auth/me` | Authenticated (`[Authorize]`) | Returns info for the currently authenticated user |

### Movies (`/api/v1/movies`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/movies` | Public | Paginated, filtered, and sorted movie list |
| `GET` | `/api/v1/movies/{id}` | Public | Single movie by ID (optional `?withActors=true`) |
| `GET` | `/api/v1/movies/{id}/details` | Public | Full movie details including cast, genres, and reviews |
| `POST` | `/api/v1/movies` | `Admin` role | Create a new movie |
| `PUT` | `/api/v1/movies/{id}` | `Admin` role | Full update of an existing movie |
| `PATCH` | `/api/v1/movies/{id}` | `Admin` role | Partial update using JSON Patch (`RFC 6902`) |
| `DELETE` | `/api/v1/movies/{id}` | Policy: `CanDeleteMovies` | Requires `Admin` role **and** `CanDeleteMovies=true` claim |
| `POST` | `/api/v1/movies/{movieId}/actors` | `Admin` role | Create a new actor and assign to movie |
| `POST` | `/api/v1/movies/{movieId}/actors/{actorId}` | `Admin` role | Assign an existing actor with a role to movie |

### Actors (`/api/v1/actors`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/actors` | Public | Paginated list of actors |
| `GET` | `/api/v1/actors/{id}` | Public | Single actor by ID |
| `POST` | `/api/v1/actors` | `Admin` role | Create a new actor |
| `PUT` | `/api/v1/actors/{id}` | `Admin` role | Update an existing actor |

### Reviews (`/api/v1`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/movies/{movieId}/reviews` | Public | Paginated reviews for a movie |
| `POST` | `/api/v1/movies/{movieId}/reviews` | Authenticated (`[Authorize]`) | Submit a review (`User` or `Admin`) |
| `DELETE` | `/api/v1/reviews/{id}` | `Admin` role | Delete a review |

### Reports (`/api/v1/reports`)
| Method | Endpoint | Access | Description |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/reports/movies/top5pergenre` | Public | Top 5 highest-rated movies per genre |
| `GET` | `/api/v1/reports/movies/average-ratings` | Public | Paginated average movie ratings per genre |
| `GET` | `/api/v1/reports/actors/most-active` | Public | Most active actors ranked by appearances |
| `GET` | `/api/v1/reports/movies/longest-per-country` | Public | Paginated longest movies per country |
| `GET` | `/api/v1/reports/movies/with-most-reviews` | Public | Movies with the highest review counts |
| `GET` | `/api/v1/reports/genres/popular` | Public | Paginated genres ranked by popularity |

---

## Running Tests

Run the full suite of architecture, unit, and integration tests from the solution root:

```bash
dotnet test
```

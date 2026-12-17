# MovieInfo API

MovieInfo is a versioned ASP.NET Core REST API for a movie catalogue. It manages movies, cast assignments, actors, reviews, and reporting data, with SQL Server persistence through Entity Framework Core.

> [!IMPORTANT]
> This is a learning/demo project, not a production-ready identity system. The login implementation uses a hard-coded demonstration account, and the checked-in JWT signing key is a development default. Replace the authentication implementation and configure a unique secret before exposing the API or using real data. This README intentionally does not repeat the demonstration credentials or signing key.

## Contents

- [Features](#features)
- [Architecture and projects](#architecture-and-projects)
- [Prerequisites](#prerequisites)
- [Quick start](#quick-start)
- [Configuration](#configuration)
- [Database and migrations](#database-and-migrations)
- [API reference](#api-reference)
- [Authentication](#authentication)
- [Validation and background work](#validation-and-background-work)
- [Responses and errors](#responses-and-errors)
- [Tests](#tests)
- [License](#license)

## Features

- Version 1 HTTP API (`/api/v1`) for movies, actors, reviews, authentication, and reports.
- Paginated movie, actor, review, and selected report queries.
- Movie filtering by genre, release year, and actor name.
- Movie detail responses with cast, genres, and reviews; movie responses can optionally include cast.
- Movie create, full update, JSON Patch, deletion, and movie/actor cast assignments.
- Actor create and update operations.
- JWT bearer authentication on write operations and the current-user endpoint.
- Reports for top-rated movies per genre, genre ratings, actor activity, longest movies by country, review counts, and genre popularity.
- SQL Server persistence, EF Core migrations, and sample catalogue data.
- Problem Details error responses, JSON content negotiation, and versioned OpenAPI/Scalar documentation in Development.
- A hosted service that periodically removes excess reviews from older movies.
- Architecture, unit, and API integration tests.

## Architecture and projects

The solution is split into projects with distinct responsibilities. `MovieInfo.API` is the composition root; it wires up the HTTP pipeline, dependency injection, persistence, authentication, API versioning, and hosted services. The controllers depend on application contracts, while application services use core repository and Unit of Work abstractions implemented by the data project.

| Project | Responsibility |
|---|---|
| `MovieInfo.API` | ASP.NET Core host, startup, dependency injection, middleware, configuration, and OpenAPI/Scalar setup |
| `MovieInfo.Presentation` | Versioned HTTP controllers and API conventions |
| `MovieInfo.Service.Contracts` | Application service interfaces |
| `MovieInfo.Services` | Application workflows, business rules, mappings, and demonstration authentication |
| `MovieInfo.Core` | Domain models, repository and Unit of Work interfaces, exceptions, and JWT options |
| `MovieInfo.Shared` | Request/response DTOs, pagination types, and report DTOs |
| `MovieInfo.Data` | EF Core context, entity configuration, repositories, migrations, and seeding |
| `MovieInfo.Tests` | Architecture, unit, exception-handler, and integration tests |

The solution uses the Repository and Unit of Work patterns. Persistence interfaces are declared in `MovieInfo.Core`; their EF Core implementations are in `MovieInfo.Data`.

## Technology stack

- C# and .NET 10
- ASP.NET Core Web API and API Versioning
- Entity Framework Core 10 with SQL Server
- JWT bearer authentication
- Newtonsoft.Json and JSON Patch
- OpenAPI and Scalar
- xUnit v3, Moq, EF Core InMemory, ASP.NET Core MVC Testing, and Coverlet

## Prerequisites

- .NET 10 SDK
- A reachable Microsoft SQL Server instance and a connection string with appropriate permissions
- Git

The committed default connection string targets SQL Server at `localhost` and uses trusted/integrated authentication. Change it if that does not match your local SQL Server setup.

## Quick start

Clone and restore the solution:

```powershell
git clone https://github.com/ShahramJam/MovieInfo.git
Set-Location MovieInfo
dotnet restore .\MovieInfo.slnx
```

Configure the connection string as described in [Configuration](#configuration), then build and run the HTTPS launch profile:

```powershell
dotnet build .\MovieInfo.slnx
dotnet run --project .\MovieInfo.API\MovieInfo.API.csproj --launch-profile https
```

The launch profile sets the environment to `Development` and listens at:

- HTTP: `http://localhost:5262`
- HTTPS: `https://localhost:7122`

In Development, the API applies EF Core migrations and seeds sample catalogue data at startup when the database contains no movies. Scalar documentation is available at `https://localhost:7122/scalar/v1`; the OpenAPI document is at `https://localhost:7122/openapi/v1.json`. If the local HTTPS certificate is not trusted, run `dotnet dev-certs https --trust`.

## Configuration

The API reads standard ASP.NET Core configuration. Use User Secrets for local development and environment variables or a managed secret store for deployed environments; do not commit real credentials.

| Configuration key | Purpose |
|---|---|
| `ConnectionStrings:MovieInfoDb` | SQL Server connection string; required |
| `JwtSettings:Secret` | JWT signing key; must be at least 32 UTF-8 bytes |
| `JwtSettings:Issuer` | Token issuer; must be configured and match during validation |
| `JwtSettings:Audience` | Token audience; must be configured and match during validation |
| `JwtSettings:ExpiresInMinutes` | Access-token lifetime; defaults to 60 minutes |

Initialize User Secrets once, then set the connection string and a unique JWT key:

```powershell
dotnet user-secrets init --project .\MovieInfo.API\MovieInfo.API.csproj
dotnet user-secrets set "ConnectionStrings:MovieInfoDb" "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true" --project .\MovieInfo.API\MovieInfo.API.csproj
dotnet user-secrets set "JwtSettings:Secret" "<replace-with-a-unique-random-secret-of-at-least-32-bytes>" --project .\MovieInfo.API\MovieInfo.API.csproj
```

You can also override configuration with environment variables. Double underscores (`__`) represent configuration hierarchy:

```powershell
$env:ConnectionStrings__MovieInfoDb = "<your SQL Server connection string>"
$env:JwtSettings__Secret = "<your unique random secret of at least 32 bytes>"
dotnet run --project .\MovieInfo.API\MovieInfo.API.csproj --launch-profile https
```

Changing `JwtSettings` does not replace the hard-coded demonstration login. See [Authentication](#authentication) before using this API outside a local demo.

## Database and migrations

EF Core migrations are in `MovieInfo.Data\Migrations`. The database model includes movies, movie details, genres, directors, countries, actors, movie/actor roles, and reviews.

On normal host startup, automatic migrations and the initial seed call run only in the Development environment. The EF Core context also registers seeding callbacks that insert the sample catalogue when there are no movies; those callbacks may run whenever EF Core applies migrations. Review the seeder and its data before running migrations in any environment that must not contain sample data.

Install the EF Core CLI tool if it is not already available. Use a tool version that matches the EF Core packages in the solution (currently 10.0.15):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

Apply migrations:

```powershell
dotnet ef database update --project .\MovieInfo.Data\MovieInfo.Data.csproj --startup-project .\MovieInfo.API\MovieInfo.API.csproj
```

Create a migration after changing domain models or EF Core configuration:

```powershell
dotnet ef migrations add <MigrationName> --project .\MovieInfo.Data\MovieInfo.Data.csproj --startup-project .\MovieInfo.API\MovieInfo.API.csproj
```

## API reference

All listed routes use API version 1 and begin with `/api/v1`. The API versioning configuration also reads the `X-Api-Version` header. The Scalar UI and OpenAPI document are exposed in Development (see [Quick start](#quick-start)).

### Movies

| Method | Route | Authentication | Description |
|---|---|---|---|
| `GET` | `/api/v1/movies` | Public | Paged, filterable movie list |
| `GET` | `/api/v1/movies/{id}` | Public | Get one movie; `withActors=true` includes its cast |
| `GET` | `/api/v1/movies/{id}/details` | Public | Get extended movie details, including cast, genres, and reviews |
| `POST` | `/api/v1/movies` | Bearer token | Create a movie |
| `PUT` | `/api/v1/movies/{id}` | Bearer token | Replace a movie |
| `PATCH` | `/api/v1/movies/{id}` | Bearer token | Apply a JSON Patch document |
| `DELETE` | `/api/v1/movies/{id}` | Bearer token | Delete a movie |
| `POST` | `/api/v1/movies/{movieId}/actors` | Bearer token | Create an actor and assign them to the movie |
| `POST` | `/api/v1/movies/{movieId}/actors/{actorId}` | Bearer token | Assign an existing actor and role to the movie |

The movie list accepts `page`, `pageSize`, `genre`, `year`, `actor`, and `withActors` query parameters. For example: `/api/v1/movies?page=1&pageSize=10&genre=Drama&year=2010&withActors=true`.

### Actors

| Method | Route | Authentication | Description |
|---|---|---|---|
| `GET` | `/api/v1/actors` | Public | Paged actor list |
| `GET` | `/api/v1/actors/{id}` | Public | Get one actor |
| `POST` | `/api/v1/actors` | Bearer token | Create an actor |
| `PUT` | `/api/v1/actors/{id}` | Bearer token | Update an actor |

### Reviews

| Method | Route | Authentication | Description |
|---|---|---|---|
| `GET` | `/api/v1/movies/{movieId}/reviews` | Public | Paged reviews for a movie |
| `POST` | `/api/v1/movies/{movieId}/reviews` | Bearer token | Add a review |
| `DELETE` | `/api/v1/reviews/{id}` | Bearer token | Delete a review |

### Reports

| Method | Route | Authentication | Description |
|---|---|---|---|
| `GET` | `/api/v1/reports/movies/top5pergenre` | Public | Up to five highest-rated movies per genre |
| `GET` | `/api/v1/reports/movies/average-ratings` | Public | Paginated average review ratings by genre |
| `GET` | `/api/v1/reports/actors/most-active` | Public | Actor or actors with the most movie appearances |
| `GET` | `/api/v1/reports/movies/longest-per-country` | Public | Paginated longest movie(s) by country |
| `GET` | `/api/v1/reports/movies/with-most-reviews` | Public | Movie or movies with the most reviews |
| `GET` | `/api/v1/reports/genres/popular` | Public | Paginated genres ordered by movie count |

### Authentication endpoints

| Method | Route | Authentication | Description |
|---|---|---|---|
| `POST` | `/api/v1/auth/login` | Public | Exchange the demonstration login for a JWT access token |
| `GET` | `/api/v1/auth/me` | Bearer token | Return information for the authenticated user |

Collection endpoints use `page` and `pageSize`: the default page is `1`, the default page size is `10`, and the maximum page size is `100`. This applies to movies, actors, reviews, and the paginated reports noted above.

## Authentication

Send login requests as JSON with `username` and `password` fields:

```json
{
  "username": "<demo username>",
  "password": "<demo password>"
}
```

The login endpoint returns `accessToken` and `expiresAtUtc`. Send the returned token to protected routes in this header:

```text
Authorization: Bearer <access-token>
```

The current `AuthService` compares the request against one hard-coded demonstration account; there is no user database, registration endpoint, or configurable credential store. The token settings are configurable, but the login credentials are not. Replace this implementation with an appropriate identity provider or securely managed user store before deploying the API. Read operations and reports are public; the route tables above identify endpoints that require a bearer token.

## Validation and background work

Important application rules include:

- Movie titles must be unique. A movie needs at least one genre, and referenced director, country, genre, and actor IDs must exist.
- Movie release years must be from 1888 through the next calendar year.
- Budgets cannot be negative. A movie in the Documentary genre cannot have a budget over 1,000,000 or more than 10 actors.
- Review ratings must be from 1 to 5. Reviewer names are limited to 100 characters and comments to 2,000 characters; a reviewer can submit only one review per movie.
- Movies more than 20 years old can have at most five reviews; other movies can have at most ten.
- Pagination defaults to page 1 and 10 results, with page sizes capped at 100.

`ReviewCleanupBackgroundService` runs immediately when the API starts and then every ten minutes. It removes excess reviews from movies older than 20 years, restoring the five-review limit for those movies.

## Responses and errors

Successful reads return `200 OK`; create operations return `201 Created`; update and delete operations return `204 No Content` unless otherwise noted. Failures use ASP.NET Core Problem Details responses.

| Status | Meaning |
|---|---|
| `400` | Invalid request or business rule violation |
| `401` | Missing/invalid bearer token or invalid demonstration login |
| `404` | Requested resource was not found |
| `406` | The request's `Accept` header does not allow JSON |
| `409` | Conflicting data, such as a duplicate movie title or review |
| `500` | Unexpected server error; internal exception details are not returned |

Requests should accept JSON (`Accept: application/json` or `*/*`). Movie `PATCH` requests use a JSON Patch document. The API returns a generic detail for unexpected server errors and logs the exception on the server.

## Tests

Run the complete test suite from the repository root:

```powershell
dotnet test .\MovieInfo.slnx
```

`MovieInfo.Tests` covers architecture boundaries, movie and review service behavior, global exception handling, and API integration flows using `WebApplicationFactory` and EF Core InMemory.

## License

There is currently no license file in this repository. Do not assume a license; add one before distributing or reusing the project beyond its intended educational/demo use.

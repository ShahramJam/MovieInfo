# MovieInfo API

MovieInfo is a RESTful ASP.NET Core Web API for managing movies, actors, reviews, and movie data. The solution is organized around Clean Architecture principles with separate API, application, domain, data, presentation, and shared projects.

**Repository:** [ShahramJam/MovieInfo](https://github.com/ShahramJam/MovieInfo)

## Features

- CRUD operations for movies and actors
- Movie details, directors, countries, genres, cast associations, and roles
- Paginated movie, actor, and review listings
- Filtering movies by genre, year, and actor
- Review creation, listing, and deletion
- Movie reports and aggregate statistics
- JSON Patch support for partial movie updates
- Data validation and RFC 9457-style problem responses
- Global exception handling
- SQL Server persistence through Entity Framework Core
- Development database seeding
- Background cleanup for excessive reviews
- OpenAPI documentation and Scalar API reference in Development

## Technology Stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Newtonsoft JSON / JSON Patch
- ASP.NET Core OpenAPI
- Scalar API reference
- xUnit and Moq

## Architecture

The solution contains the following projects:

```text
MovieInfo.slnx
├── MovieInfo.API               # Composition root and HTTP configuration
├── MovieInfo.Core              # Domain models and core interfaces
├── MovieInfo.Data              # EF Core context, repositories, migrations, and seeding
├── MovieInfo.Service.Contracts # Service interfaces and contracts
├── MovieInfo.Services          # Application/service implementations
├── MovieInfo.Shared            # Shared models and utilities
├── MovieInfo.Presentation      # API presentation and endpoint components
└── MovieInfo.Tests             # Unit tests
```

### Dependency flow

```text
MovieInfo.Presentation / MovieInfo.API
                    ↓
          MovieInfo.Services
                    ↓
     MovieInfo.Service.Contracts
                    ↓
         MovieInfo.Core / Shared
                    ↓
           MovieInfo.Data
```

- **API** hosts the application and configures dependency injection, middleware, and startup behavior.
- **Presentation** contains HTTP-facing controllers or endpoint-related components.
- **Services** implements application use cases and orchestrates domain operations.
- **Service.Contracts** defines service abstractions.
- **Core** contains domain entities and repository or application contracts.
- **Shared** provides reusable models and support types.
- **Data** implements persistence through Entity Framework Core and repositories.
- **Tests** verifies service behavior and global exception handling using unit tests.

## Main Domain Models

- `Movie`
- `MovieDetails`
- `Actor`
- `MovieActor`
- `Director`
- `Country`
- `Genre`
- `Review`

`MovieActor` represents a movie–actor association and stores the actor's role in the movie.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server or SQL Server LocalDB
- Optional: Visual Studio 2022/2026 or Visual Studio Code

The default development connection uses Windows authentication:

```json
{
  "ConnectionStrings": {
    "MovieInfoDb": "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ShahramJam/MovieInfo.git
cd MovieInfo
```

### 2. Configure SQL Server

Update `MovieInfo.API/appsettings.json`, or provide a connection string through user secrets or environment variables.

Using .NET user secrets:

```bash
cd MovieInfo.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MovieInfoDb" "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

### 3. Restore dependencies

```bash
dotnet restore MovieInfo.slnx
```

### 4. Apply migrations

Install the EF Core CLI tool if needed:

```bash
dotnet tool install --global dotnet-ef
```

Update the database:

```bash
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
```

### 5. Run the API

```bash
dotnet run --project MovieInfo.API
```

Development documentation routes are typically:

- OpenAPI JSON: `https://localhost:7122/openapi/v1.json`
- Scalar UI: `https://localhost:7122/scalar/v1`

The exact ports are defined by the launch profile in `MovieInfo.API/Properties/launchSettings.json`.

## API Overview

All resource endpoints use JSON request and response bodies.

### Pagination

Paginated endpoints accept:

```text
page=1
pageSize=10
```

Default normalization behavior:

- `page` defaults to `1`
- `pageSize` defaults to `10`
- Maximum `pageSize` is `100`

A paginated response has this shape:

```json
{
  "data": [],
  "meta": {
    "totalItems": 0,
    "page": 1,
    "totalPages": 0,
    "pageSize": 10
  }
}
```

## Movies

Base route: `/api/movies`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies` | Get a paginated, filterable movie list |
| `GET` | `/api/movies/{id}` | Get one movie |
| `GET` | `/api/movies/{id}/details` | Get detailed movie information |
| `POST` | `/api/movies` | Create a movie |
| `PUT` | `/api/movies/{id}` | Replace a movie and its associations |
| `PATCH` | `/api/movies/{id}` | Partially update a movie |
| `DELETE` | `/api/movies/{id}` | Delete a movie |
| `POST` | `/api/movies/{movieId}/actors` | Add an actor to a movie |
| `POST` | `/api/movies/{movieId}/actors/{actorId}` | Add an actor with a role |

### Filter movies

```http
GET /api/movies?page=1&pageSize=10&genre=Drama&year=1994&actor=Tim%20Robbins&withActors=true
```

Supported query parameters: `page`, `pageSize`, `genre`, `year`, `actor`, and `withActors`.

### Create a movie

```http
POST /api/movies
Content-Type: application/json

{
  "title": "Example Movie",
  "year": 2026,
  "duration": 120,
  "directorId": 1,
  "countryId": 1,
  "genreIds": [1, 8],
  "actorIds": [1, 2],
  "movieDetails": {
    "synopsis": "A short synopsis.",
    "language": "English",
    "budget": 1500000
  }
}
```

### JSON Patch

```http
PATCH /api/movies/1
Content-Type: application/json-patch+json

[
  { "op": "replace", "path": "/title", "value": "Updated Title" },
  { "op": "replace", "path": "/year", "value": 2025 },
  { "op": "replace", "path": "/duration", "value": 150 },
  { "op": "replace", "path": "/movieDetails/budget", "value": 500000 }
]
```

## Actors

Base route: `/api/actors`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/actors?page=1&pageSize=10` | Get paginated actors |
| `GET` | `/api/actors/{id}` | Get one actor |
| `POST` | `/api/actors` | Create an actor |
| `PUT` | `/api/actors/{id}` | Update an actor |

## Reviews

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies/{movieId}/reviews?page=1&pageSize=10` | Get paginated movie reviews |
| `POST` | `/api/movies/{movieId}/reviews` | Create a review |
| `DELETE` | `/api/reviews/{id}` | Delete a review |

Example:

```http
POST /api/movies/1/reviews
Content-Type: application/json

{
  "reviewerName": "Alex",
  "comment": "An excellent movie with memorable performances.",
  "rating": 5
}
```

Review validation includes:

- Reviewer name: 1–100 characters
- Comment: 1–2,000 characters
- Rating: 1–5
- One review per reviewer per movie
- Maximum 10 reviews per movie
- Maximum 5 reviews for movies older than 20 years

## Reports

Base route: `/api/reports`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/reports/movies/top5pergenre` | Top five rated movies per genre |
| `GET` | `/api/reports/movies/average-ratings?page=1&pageSize=10` | Average ratings and review counts |
| `GET` | `/api/reports/actors/most-active` | Actors ordered by number of movies |
| `GET` | `/api/reports/movies/longest-per-country?page=1&pageSize=10` | Longest movie in each country |
| `GET` | `/api/reports/movies/with-most-reviews` | Movies ordered by review count |
| `GET` | `/api/reports/genres/popular?page=1&pageSize=10` | Genres ordered by movie count |

## Business Rules

1. A movie is limited to 10 reviews.
2. An actor cannot be associated with the same movie more than once.
3. Movie budgets cannot be negative.
4. Movies older than 20 years are limited to 5 reviews.
5. Documentaries cannot have more than 10 actors or a budget greater than 1,000,000.
6. Movie titles must be unique.
7. Release year must be at least 1888 and no more than one year in the future.
8. The same reviewer cannot review the same movie twice.

## HTTP Status Codes

| Status | When it is returned |
|---|---|
| `200 OK` | Successful read operation |
| `201 Created` | Resource created successfully |
| `204 No Content` | Successful update or delete |
| `400 Bad Request` | Invalid or rule-breaking request |
| `404 Not Found` | Resource does not exist |
| `409 Conflict` | Duplicate title, association, or review |
| `500 Internal Server Error` | Unexpected server-side exception |

The API uses ASP.NET Core `ProblemDetails` and a global exception handler for validation, conflict, and error responses.

## Testing

The solution contains the `MovieInfo.Tests` unit test project. It uses xUnit test cases and Moq to isolate services and infrastructure from repository dependencies.

Test coverage includes:

- Movie creation rules, including duplicate titles, negative budgets, documentary restrictions, and missing movies
- Review limits for old and recent movies, duplicate reviewers, and successful review creation
- Mapping of API exceptions to HTTP status codes and RFC 9457-style `ProblemDetails` responses
- Suppression of sensitive exception details for unhandled server errors

Run all tests:

```bash
dotnet test MovieInfo.slnx
```

Run the test project directly:

```bash
dotnet test MovieInfo.Tests/MovieInfo.Tests.csproj
```

## Development Commands

```bash
dotnet restore
dotnet build MovieInfo.slnx
dotnet test MovieInfo.slnx
dotnet run --project MovieInfo.API
dotnet ef migrations add MigrationName --project MovieInfo.Data --startup-project MovieInfo.API
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
dotnet ef migrations remove --project MovieInfo.Data --startup-project MovieInfo.API
```

## Security and Production Notes

- Authentication and authorization are not configured for protected endpoints.
- Do not commit real SQL Server credentials or connection strings.
- Supply production secrets through environment variables or a secret manager.
- Restrict CORS if a browser client is added.
- Replace trusted-development SQL Server configuration before deployment.
- HTTPS redirection is enabled.

## License

No license file is currently included. Add an appropriate license if the project will be reused or distributed.

# MovieInfo API

A RESTful ASP.NET Core API for managing movies and associated people and metadata. The solution follows Clean Architecture principles with separate API, presentation, application, domain, data, shared, and test projects.

**Repository:** [ShahramJam/MovieInfo](https://github.com/ShahramJam/MovieInfo)

## Features

- Create, read, update, and delete movies
- Manage actors and movie–actor associations
- Create, list, and delete movie reviews
- Filter and paginate movies and actors
- Retrieve movie details, reports, and aggregate statistics
- Support partial movie updates with JSON Patch
- Persist data with Entity Framework Core and SQL Server
- Provide OpenAPI and Scalar documentation in Development
- Return consistent RFC 9457-style `ProblemDetails` responses
- Include unit, integration, and architecture tests

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Newtonsoft.Json and JSON Patch
- ASP.NET Core OpenAPI
- Scalar
- xUnit and Moq

## Architecture

```text
MovieInfo.slnx
├── MovieInfo.API               # Application startup and configuration
├── MovieInfo.Presentation      # HTTP controllers
├── MovieInfo.Services          # Application use cases
├── MovieInfo.Service.Contracts # Service interfaces and DTO contracts
├── MovieInfo.Core              # Domain entities and core abstractions
├── MovieInfo.Data              # EF Core context, repositories, and migrations
├── MovieInfo.Shared            # Shared models and utilities
└── MovieInfo.Tests             # Unit, integration, and architecture tests
```

Dependency direction:

```text
API → Presentation → Services → Service.Contracts
                              ↘ Core + Shared
                                  ↓
                                Data
```

- **API** configures dependency injection, middleware, database access, OpenAPI, and startup behavior.
- **Presentation** exposes HTTP controllers and API contracts.
- **Services** implements application use cases.
- **Service.Contracts** defines service interfaces and DTO contracts.
- **Core** contains domain models and repository abstractions.
- **Shared** contains reusable request, response, and utility types.
- **Data** implements persistence using Entity Framework Core.
- **Tests** validates behavior, exceptions, integration points, and architecture constraints.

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
- SQL Server or SQL Server LocalDB
- Git
- Optional: Visual Studio 2022/2026 or Visual Studio Code

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ShahramJam/MovieInfo.git
cd MovieInfo
```

### 2. Configure SQL Server

Set `ConnectionStrings:MovieInfoDb` in `MovieInfo.API/appsettings.json`, or override it with user secrets or an environment variable.

Example:

```json
{
  "ConnectionStrings": {
    "MovieInfoDb": "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Using .NET user secrets:

```bash
cd MovieInfo.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MovieInfoDb" "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
cd ..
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

In Development, OpenAPI and Scalar are available under the ports configured in `MovieInfo.API/Properties/launchSettings.json`.

- OpenAPI JSON: `https://localhost:<port>/openapi/v1.json`
- Scalar UI: `https://localhost:<port>/scalar/v1`

## API Overview

All resource endpoints use JSON request and response bodies unless otherwise noted.

### Pagination

```text
page=1
pageSize=10
```

- `page` defaults to `1`
- `pageSize` defaults to `10`
- Maximum `pageSize` is `100`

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

### Movies

Base route: `/api/movies`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies` | Get a paginated, filterable movie list |
| `GET` | `/api/movies/{id}` | Get one movie |
| `GET` | `/api/movies/{id}/details` | Get detailed movie information |
| `POST` | `/api/movies` | Create a movie |
| `PUT` | `/api/movies/{id}` | Replace a movie |
| `PATCH` | `/api/movies/{id}` | Partially update a movie |
| `DELETE` | `/api/movies/{id}` | Delete a movie |
| `POST` | `/api/movies/{movieId}/actors` | Add an actor association |
| `POST` | `/api/movies/{movieId}/actors/{actorId}` | Add an actor with a role |

Filter example:

```http
GET /api/movies?page=1&pageSize=10&genre=Drama&year=1994&actor=Tim%20Robbins&withActors=true
```

Supported filters: `page`, `pageSize`, `genre`, `year`, `actor`, and `withActors`.

Create example:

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

JSON Patch example:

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

### Actors

Base route: `/api/actors`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/actors?page=1&pageSize=10` | Get paginated actors |
| `GET` | `/api/actors/{id}` | Get one actor |
| `POST` | `/api/actors` | Create an actor |
| `PUT` | `/api/actors/{id}` | Update an actor |

### Reviews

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

Review validation:

- Reviewer name: 1–100 characters
- Comment: 1–2,000 characters
- Rating: 1–5
- One review per reviewer per movie
- Maximum 10 reviews per movie
- Maximum 5 reviews for movies older than 20 years

### Reports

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

1. A movie can have at most 10 reviews.
2. An actor cannot be associated with the same movie more than once.
3. Movie budgets cannot be negative.
4. Movies older than 20 years can have at most 5 reviews.
5. Documentaries can have at most 10 actors and a budget no greater than 1,000,000.
6. Movie titles must be unique.
7. Release year must be at least 1888 and no more than one year in the future.
8. The same reviewer cannot review the same movie twice.

## HTTP Responses

| Status | Meaning |
|---|---|
| `200 OK` | Successful read or update operation |
| `201 Created` | Resource created successfully |
| `204 No Content` | Successful update or delete |
| `400 Bad Request` | Invalid or rule-breaking request |
| `404 Not Found` | Resource does not exist |
| `409 Conflict` | Duplicate title, association, or review |
| `500 Internal Server Error` | Unexpected server-side exception |

The API uses ASP.NET Core `ProblemDetails` and a global exception handler for validation, conflict, and server errors.

## Testing

The test project includes unit, integration, and architecture tests.

Coverage includes:

- Movie and review business rules
- Duplicate titles and associations
- Negative budgets and documentary restrictions
- Review limits and duplicate reviewers
- Exception-to-HTTP response mapping
- Sensitive exception detail suppression
- Architecture dependency constraints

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
dotnet restore MovieInfo.slnx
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

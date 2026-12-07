# MovieInfo API

A RESTful ASP.NET Core Web API for managing movies, actors, reviews, and movie reports. The solution is an educational Clean Architecture project that separates HTTP concerns, application use cases, domain logic, contracts, and persistence.

**Repository:** [ShahramJam/MovieInfo](https://github.com/ShahramJam/MovieInfo)

## Features

- CRUD operations for movies
- Actor management and movie–actor associations
- Movie reviews with validation and business rules
- Filtering and pagination
- JSON Patch support for partial movie updates
- Movie details and reporting endpoints
- Entity Framework Core with SQL Server
- OpenAPI and Scalar API documentation
- Unit, integration, and architecture tests
- Centralized RFC 9457-style `ProblemDetails` responses

## Technology

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Newtonsoft.Json and ASP.NET Core JSON Patch
- ASP.NET Core OpenAPI
- Scalar
- xUnit, Moq, and coverlet

## Project Structure

```text
MovieInfo.slnx
├── MovieInfo.API               # Application startup and configuration
├── MovieInfo.Presentation      # HTTP controllers
├── MovieInfo.Services          # Application use cases
├── MovieInfo.Service.Contracts # Service interfaces and DTOs
├── MovieInfo.Core              # Domain entities and abstractions
├── MovieInfo.Data              # EF Core context, repositories, and migrations
├── MovieInfo.Shared            # Shared models and utilities
└── MovieInfo.Tests             # Unit, integration, and architecture tests
```

The dependency direction is:

```text
API → Presentation → Services → Service.Contracts
                              ↘ Core + Shared
                                  ↓
                                Data
```

- **API**: dependency injection, middleware, database configuration, and startup.
- **Presentation**: versioned HTTP controllers and API resources.
- **Services**: application use cases and service implementations.
- **Service Contracts**: interfaces and request/response DTOs.
- **Core**: domain entities and repository abstractions.
- **Data**: Entity Framework Core persistence and migrations.
- **Shared**: reusable models and utilities.
- **Tests**: behavior, integration, exception mapping, and architecture tests.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server LocalDB
- Git
- Visual Studio 2022/2026 or Visual Studio Code (optional)

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/ShahramJam/MovieInfo.git
cd MovieInfo
```

### 2. Configure SQL Server

Set `ConnectionStrings:MovieInfoDb` in `MovieInfo.API/appsettings.json`, or provide it through user secrets or an environment variable.

```json
{
  "ConnectionStrings": {
    "MovieInfoDb": "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Alternatively, use .NET user secrets:

```bash
cd MovieInfo.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:MovieInfoDb" "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
cd ..
```

### 3. Restore and build

```bash
dotnet restore MovieInfo.slnx
dotnet build MovieInfo.slnx
```

### 4. Apply migrations

Install the EF Core CLI if it is not already available:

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

In the Development environment, API documentation is typically available at:

- OpenAPI JSON: `https://localhost:<port>/openapi/v1.json`
- Scalar UI: `https://localhost:<port>/scalar/v1`

The exact HTTPS and HTTP ports are defined in `MovieInfo.API/Properties/launchSettings.json`.

## API Overview

All resource endpoints use JSON request and response bodies unless otherwise noted.

### Pagination

List endpoints support `page` and `pageSize` query parameters:

```text
page=1
pageSize=10
```

- `page` defaults to `1`.
- `pageSize` defaults to `10`.
- `pageSize` is limited to `100`.

### Movies

Base route: `/api/movies`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies` | Get a paginated, filterable movie list |
| `GET` | `/api/movies/{id}` | Get a movie |
| `GET` | `/api/movies/{id}/details` | Get detailed movie information |
| `POST` | `/api/movies` | Create a movie |
| `PUT` | `/api/movies/{id}` | Replace a movie |
| `PATCH` | `/api/movies/{id}` | Partially update a movie |
| `DELETE` | `/api/movies/{id}` | Delete a movie |
| `POST` | `/api/movies/{movieId}/actors` | Add an actor association |
| `POST` | `/api/movies/{movieId}/actors/{actorId}` | Add an actor with a role |

Supported movie filters include `genre`, `year`, `actor`, and `withActors`.

Example:

```http
GET /api/movies?page=1&pageSize=10&genre=Drama&year=1994&withActors=true
```

Create a movie:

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

Partially update a movie:

```http
PATCH /api/movies/1
Content-Type: application/json-patch+json

[
  { "op": "replace", "path": "/title", "value": "Updated Title" },
  { "op": "replace", "path": "/year", "value": 2025 },
  { "op": "replace", "path": "/duration", "value": 150 }
]
```

### Actors

Base route: `/api/actors`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/actors?page=1&pageSize=10` | Get paginated actors |
| `GET` | `/api/actors/{id}` | Get an actor |
| `POST` | `/api/actors` | Create an actor |
| `PUT` | `/api/actors/{id}` | Update an actor |

### Reviews

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies/{movieId}/reviews?page=1&pageSize=10` | Get movie reviews |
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
| `GET` | `/api/reports/movies/average-ratings` | Average ratings and review counts |
| `GET` | `/api/reports/actors/most-active` | Actors ordered by number of movies |
| `GET` | `/api/reports/movies/longest-per-country` | Longest movie in each country |
| `GET` | `/api/reports/movies/with-most-reviews` | Movies ordered by review count |
| `GET` | `/api/reports/genres/popular` | Genres ordered by movie count |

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

The API uses ASP.NET Core `ProblemDetails` and centralized exception handling to provide consistent error responses.

## Testing

The test project includes unit, integration, and architecture tests covering:

- Movie and review business rules
- Duplicate titles and actor associations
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
- Do not commit SQL Server credentials or connection strings.
- Use environment variables or a secret manager for production secrets.
- Restrict CORS if a browser client is added.
- Replace development database settings before deployment.
- HTTPS redirection is enabled.

## License

No license file is currently included. Add an appropriate license if the project will be reused or distributed.

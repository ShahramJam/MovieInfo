# MovieInfo API

MovieInfo is a RESTful ASP.NET Core Web API for managing movies and related information. It follows a Clean Architecture-inspired three-project structure and provides CRUD operations, JSON Patch support, pagination, filtering, review management, reports, automatic database seeding, and EF Core migrations.

**Repository:** [ShahramJam/MovieInfo](https://github.com/ShahramJam/MovieInfo)

## Features

- CRUD operations for movies and actors
- Movie details, directors, countries, genres, actor associations, and roles
- Paginated movie, actor, and review listings
- Filtering movies by genre, year, and actor
- Review creation, listing, and deletion
- Movie reports and aggregate statistics
- JSON Patch support for partially updating movies
- Data validation and RFC 9457-style problem responses
- Global exception handling
- SQL Server persistence through Entity Framework Core
- Automatic development-environment database seeding
- Background cleanup of excessive reviews for older movies
- OpenAPI documentation and Scalar API reference in Development

## Technology Stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- Microsoft.AspNetCore.Mvc.NewtonsoftJson
- ASP.NET Core OpenAPI
- Scalar API reference

## Architecture

The solution is divided into three projects:

```text
MovieInfo.slnx
├── MovieInfo.API       # HTTP/API layer: controllers, startup, middleware, hosted services
├── MovieInfo.Core      # Domain and application contracts: entities, DTOs, mappings, interfaces
└── MovieInfo.Data      # Persistence: DbContext, EF configurations, repositories, migrations, seeding
```

### Dependency flow

```text
MovieInfo.API -> MovieInfo.Data -> MovieInfo.Core
```

- **API** exposes HTTP endpoints and configures dependency injection.
- **Core** contains domain models and repository contracts shared across layers.
- **Data** implements repository interfaces and configures the database through EF Core.

### Main domain models

- `Movie`
- `MovieDetails`
- `Actor`
- `MovieActor`
- `Director`
- `Country`
- `Genre`
- `Review`

`MovieActor` represents the many-to-many relationship between movies and actors and stores the actor's role in the movie.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server or SQL Server LocalDB
- Optional: SQL Server Management Studio or Azure Data Studio
- Optional: Visual Studio 2022/2026 or Visual Studio Code

The default connection uses Windows authentication and expects a local SQL Server instance:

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

Update `MovieInfo.API/appsettings.json` or provide a different connection string through user secrets, environment variables, or `appsettings.Development.json`.

Example user-secret key:

```text
ConnectionStrings:MovieInfoDb
```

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

Install the EF Core CLI tool if it is not already available:

```bash
dotnet tool install --global dotnet-ef
```

Update the database:

```bash
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
```

The database is also configured with EF Core seeding support.

### 5. Run the API

```bash
dotnet run --project MovieInfo.API
```

Default Development URLs:

- HTTP: `http://localhost:5262`
- HTTPS: `https://localhost:7122`

In the Development environment, the application also exposes:

- OpenAPI JSON: `https://localhost:7122/openapi/v1.json`
- Scalar UI: `https://localhost:7122/scalar/v1`

The exact Scalar/OpenAPI routes may depend on the ASP.NET Core package version.

## Database Seeding

When the API starts in Development mode, the database seeding process runs. If no movies exist, the seeder creates:

- Genre, director, and country reference data
- A catalog of actors
- A collection of sample movies
- Movie details and cast associations
- Initial reviews

Seeding does not replace existing data. It only creates the seed data set when the `Movie` table is empty.

## API Overview

All resource endpoints use JSON request and response bodies. Cancellation is supported by the server-side operations.

### Pagination

The following paginated endpoints accept these query parameters:

```text
page=1
pageSize=10
```

Defaults:

- `page`: `1`
- `pageSize`: `10`
- Maximum `pageSize`: `100`
- Invalid pages are normalized to `1`
- Invalid page sizes use `10`, except values over `100`, which use `100`

Paginated responses contain:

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
| `GET` | `/api/movies` | Get a paginated, filterable list of movies |
| `GET` | `/api/movies/{id}` | Get one movie |
| `GET` | `/api/movies/{id}/details` | Get detailed movie information |
| `POST` | `/api/movies` | Create a movie |
| `PUT` | `/api/movies/{id}` | Replace a movie and its associations |
| `PATCH` | `/api/movies/{id}` | Partially update movie title, year, duration, and details |
| `DELETE` | `/api/movies/{id}` | Delete a movie |
| `POST` | `/api/movies/{movieId}/actors` | Add an actor to a movie |
| `POST` | `/api/movies/{movieId}/actors/{actorId}` | Add an actor with a role |

### List and filter movies

```http
GET /api/movies?page=1&pageSize=10&genre=Drama&year=1994&actor=Tim%20Robbins&withActors=true
```

Supported query parameters:

| Parameter | Type | Description |
|---|---|---|
| `page` | integer | Page number |
| `pageSize` | integer | Number of items per page |
| `genre` | string | Filter by genre name |
| `year` | integer | Filter by release year |
| `actor` | string | Filter by actor name |
| `withActors` | boolean | Include actor associations and roles |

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

A request is rejected when it refers to a missing director, country, genre, or actor.

### JSON Patch

Movie fields can be updated using JSON Patch operations:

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

### Add an actor

Without a role:

```http
POST /api/movies/1/actors
Content-Type: application/json

{
  "actorId": 3
}
```

With a role:

```http
POST /api/movies/1/actors/3
Content-Type: application/json

{
  "role": "The Character"
}
```

## Actors

Base route: `/api/actors`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/actors?page=1&pageSize=10` | Get paginated actors |
| `GET` | `/api/actors/{id}` | Get one actor |
| `POST` | `/api/actors` | Create an actor |
| `PUT` | `/api/actors/{id}` | Update an actor |

Example create request:

```json
{
  "name": "Example Actor",
  "birthYear": 1990
}
```

## Reviews

Base route: `/api` for movie reviews and `/api/reviews` for deletion

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/movies/{movieId}/reviews?page=1&pageSize=10` | Get paginated reviews for a movie |
| `POST` | `/api/movies/{movieId}/reviews` | Create a review |
| `DELETE` | `/api/reviews/{id}` | Delete a review |

Create a review:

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
- A reviewer cannot review the same movie more than once
- A movie has a maximum of 10 reviews
- Movies older than 20 years have a maximum of 5 reviews

A background service runs immediately on startup and every 10 minutes thereafter. It removes the oldest excess reviews from movies older than 20 years while retaining the five highest-ID/newest reviews.

## Reports

Base route: `/api/reports`

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/reports/movies/top5pergenre` | Top five rated movies per genre |
| `GET` | `/api/reports/movies/average-ratings?page=1&pageSize=10` | Average rating and review count per genre |
| `GET` | `/api/reports/actors/most-active` | Actors ordered by number of movies |
| `GET` | `/api/reports/movies/longest-per-country?page=1&pageSize=10` | Longest movie in each country |
| `GET` | `/api/reports/movies/with-most-reviews` | Movies ordered by review count |
| `GET` | `/api/reports/genres/popular?page=1&pageSize=10` | Genres ordered by number of movies |

## Business Rules

The API currently enforces these rules:

1. A movie is limited to 10 reviews.
2. An actor cannot be associated with the same movie more than once.
3. Movie budgets cannot be negative.
4. Movies older than 20 years are limited to 5 reviews.
5. A Documentary:
   - Cannot have more than 10 actors.
   - Cannot have a budget greater than 1,000,000.
6. Movie titles must be unique.
7. Release year must be at least 1888 and no more than one year in the future.
8. The same reviewer cannot submit two reviews for the same movie.

Additional request validation is applied through data annotations, including required fields, string lengths, numeric ranges, and genre list length.

## HTTP Status Codes

| Status | When it is returned |
|---|---|
| `200 OK` | Successful read operation |
| `201 Created` | Resource created successfully |
| `204 No Content` | Successful update or delete |
| `400 Bad Request` | Invalid or rule-breaking request |
| `404 Not Found` | Requested resource does not exist |
| `409 Conflict` | Duplicate title, actor association, or review |
| `500 Internal Server Error` | Unexpected server-side exception |

Successful creation responses include route information for retrieving the new resource.

The API uses ASP.NET Core `ProblemDetails` for many validation, conflict, and error responses. A global exception handler converts other exceptions to problem responses:

- `ArgumentException` / malformed request: `400`
- `KeyNotFoundException`: `404`
- `UnauthorizedAccessException`: `401`
- Other exceptions: `500`

## Project Structure

```text
.
├── MovieInfo.API/
│   ├── Controllers/
│   ├── Extensions/DI/
│   ├── Infrastructure/
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs
├── MovieInfo.Core/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Models/
├── MovieInfo.Data/
│   ├── Configurations/
│   ├── Context/
│   ├── Migrations/
│   ├── Repositories/
│   └── Seed/
├── MovieInfo.slnx
└── README.md
```

## Development Commands

Restore packages:

```bash
dotnet restore
```

Build:

```bash
dotnet build MovieInfo.slnx
```

Run:

```bash
dotnet run --project MovieInfo.API
```

Add a migration:

```bash
dotnet ef migrations add MigrationName --project MovieInfo.Data --startup-project MovieInfo.API
```

Update the database:

```bash
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
```

Remove the latest unapplied migration:

```bash
dotnet ef migrations remove --project MovieInfo.Data --startup-project MovieInfo.API
```

## Security and Production Notes

- The project currently does not configure authentication or authorization policies. `UseAuthentication` and `UseAuthorization` are registered, but no authentication scheme or protected endpoint policy is configured.
- Do not commit real SQL Server credentials or connection strings.
- Supply production secrets through environment variables or a secret manager.
- Restrict CORS if a browser client is added; CORS is not configured in the current startup.
- Replace the trusted-development SQL Server configuration before deploying to a production environment.
- HTTPS redirection is enabled.

## License

No license file is currently included in this repository. If the project is intended for reuse or distribution, add an appropriate license file and update this section.

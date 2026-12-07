# MovieInfo API

MovieInfo is a REST API for managing a movie catalogue and related actors, reviews, ratings, genres, countries, directors, and reporting data. The project is an ASP.NET Core exercise structured around Clean Architecture and an explicit separation between domain models, application contracts and services, persistence, HTTP presentation, and tests.

The solution targets **.NET 10** and uses SQL Server with Entity Framework Core.

## Table of contents

- [Features](#features)
- [Architecture](#architecture)
- [Technology stack](#technology-stack)
- [Project structure](#project-structure)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Database setup](#database-upset)
- [API overview](#api-overview)
- [Response and error handling](#response-and-error-handling)
- [Testing](#testing)
- [Development notes](#development-notes)
- [Solution commands](#solution-commands)

## Features

- Versioned REST API (`api/v1`)
- Paginated movie, actor, review, and report queries
- Movie filtering by genre, release year, and actor
- Optional inclusion of actors in movie responses
- JSON Patch support for partial movie updates
- CRUD-style operations for movies and actors
- Movie–actor relationships with per-role descriptions
- Movie reviews and review deletion
- Aggregated reports:
  - Top five movies in each genre
  - Average ratings per genre
  - Most active actors
  - Longest movies by country
  - Movies with the most reviews
  - Popular genres
- EF Core database migrations and development seed data
- Global RFC 7807-style problem details
- Accept-header validation
- Automatic cleanup of excess reviews for old movies
- Architecture, unit, and integration tests

## Architecture

The solution follows a layered Clean Architecture dependency flow:

```text
HTTP Requests
     |
     v
MovieInfo.Presentation       Controllers and API contracts
     |
     v
MovieInfo.Service.Contracts  Application service interfaces
     |
     v
MovieInfo.Services           Application logic and business rules
     |
     v
MovieInfo.Core               Domain entities and repository contracts
     ^
     |
MovieInfo.Data                EF Core context, mappings, migrations, repositories
```

`MovieInfo.API` is the composition root. It registers controllers, persistence, application services, middleware, API versioning, documentation, exception handling, and hosted services.

The application uses the **Unit of Work** and **Repository** patterns. Controllers depend on `IServiceManager`; application services use `IUnitOfWork`; and data repositories implement interfaces declared in `MovieInfo.Core`.

## Technology stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQL Server
- ASP.NET API Versioning
- ASP.NET Core Newtonsoft JSON
- JSON Patch
- Scalar with OpenAPI
- xUnit v3
- Moq
- EF Core InMemory provider
- ASP.NET Core MVC Testing
- Coverlet

## Project structure

```text
MovieInfo.slnx

MovieInfo.API/
  Program.cs                 Application startup and middleware pipeline
  appsettings.json           SQL Server connection and logging configuration
  Extensions/DI/             API versioning, persistence, service, and seed registrations
  Infrastructure/           Exception handling, accept-header middleware, cleanup service

MovieInfo.Presentation/
  Controllers/v1/           Version 1 HTTP endpoints

MovieInfo.Service.Contracts/
  IActorService.cs           Actor application contract
  IMovieService.cs           Movie application contract
  IReviewService.cs          Review application contract
  IReportService.cs          Report application contract
  IServiceManager.cs         Service aggregate

MovieInfo.Services/
  ActorService.cs            Actor use cases
  MovieService.cs            Movie use cases and movie business rules
  ReviewService.cs           Review use cases
  ReportService.cs           Reporting use cases
  ServiceManager.cs          Service aggregate implementation
  Mappings/                  Entity/DTO mappings

MovieInfo.Core/
  Models/                   Domain entities
  Interfaces/               Repository and Unit of Work contracts
  Exceptions/               API/domain exception types

MovieInfo.Shared/
  DTOs/                     Request and response models, paging models

MovieInfo.Data/
  Context/                  EF Core DbContext
  Configurations/           Fluent API entity mappings
  Repositories/             Repository implementations
  Migrations/               EF Core migrations
  Seed/                     Development seed data
  Extensions/               EF and IQueryable/paging helpers

MovieInfo.Tests/
  ArchitectureTests.cs       Dependency and architecture rules
  MovieServiceTests.cs       Movie service tests
  ReviewServiceTests.cs      Review service tests
  GlobalExceptionHandlerTests.cs
  IntegrationTests/          In-memory WebApplicationFactory tests
```

## Getting started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server or SQL Server LocalDB-compatible setup
- Optional: Visual Studio 2022/2026 or VS Code
- Windows authentication must be available if using the default connection string

### Clone and restore

```bash
git clone https://github.com/ShahramJam/MovieInfo.git
cd MovieInfo
dotnet restore MovieInfo.slnx
```

### Configure SQL Server

The default development connection is:

```json
{
  "ConnectionStrings": {
    "MovieInfoDb": "Server=localhost;Database=MovieInfoDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

For your environment, update `MovieInfo.API/appsettings.Development.json` or an environment/user secret instead of committing credentials.

### Build and run

```bash
dotnet build MovieInfo.slnx
dotnet run --project MovieInfo.API
```

In the Development environment the API applies migrations and seeds data at startup, and exposes Scalar API documentation:

```text
https://localhost:<port>/scalar/v1
```

The exact HTTPS port is generated or defined by the launch profile in `MovieInfo.API/Properties/launchSettings.json`.

## Configuration

### Connection string

The database connection can be configured through the `ConnectionStrings:MovieInfoDb` key.

Examples:

```bash
# Linux/macOS shell
export ConnectionStrings__MovieInfoDb='Server=localhost;Database=MovieInfoDb;User Id=sa;Password=<password>;TrustServerCertificate=True'

# PowerShell
$env:ConnectionStrings__MovieInfoDb='Server=localhost;Database=MovieInfoDb;User Id=sa;Password=<password>;TrustServerCertificate=True'

dotnet run --project MovieInfo.API
```

Use environment variables or a secret store in production. The committed SQL Server URL does not contain a password.

### Environment

Set the environment explicitly when necessary:

```bash
# Linux/macOS
ASPNETCORE_ENVIRONMENT=Development dotnet run --project MovieInfo.API

# PowerShell
$env:ASPNETCORE_ENVIRONMENT='Development'
dotnet run --project MovieInfo.API
```

Development startup performs database seeding. Other environments use the normal startup registrations without the development seed call.

## Database setup

The project contains migrations under `MovieInfo.Data/Migrations`. For local database setup, install the EF Core tools if needed:

```bash
dotnet tool install --global dotnet-ef
```

Apply migrations:

```bash
dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API
```

Create a new migration after changing entities or Fluent API mappings:

```bash
dotnet ef migrations add <MigrationName> --project MovieInfo.Data --startup-project MovieInfo.API
```

The EF Core context includes domain entities for actors, countries, directors, genres, movies, movie details, reviews, and movie/actor relationships.

## API overview

All version 1 routes begin with:

```text
/api/v1
```

### Movies

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/v1/movies` | Paged and filtered movie list |
| `GET` | `/api/v1/movies/{id}?withActors=true` | One movie; optionally includes actors |
| `GET` | `/api/v1/movies/{id}/details` | Detailed movie information |
| `POST` | `/api/v1/movies` | Create a movie |
| `PUT` | `/api/v1/movies/{id}` | Replace a movie |
| `PATCH` | `/api/v1/movies/{id}` | Apply a JSON Patch document |
| `DELETE` | `/api/v1/movies/{id}` | Delete a movie |
| `POST` | `/api/v1/movies/{movieId}/actors` | Add an actor to a movie |
| `POST` | `/api/v1/movies/{movieId}/actors/{actorId}` | Add an actor and role to a movie |

Movie list query parameters include:

| Parameter | Description |
|---|---|
| `pageNumber` | Page number |
| `pageSize` | Number of items per page |
| `genre` | Filter by genre name |
| `year` | Filter by release year |
| `actor` | Filter by actor name |
| `withActors` | Include associated actor data |

### Actors

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/v1/actors?pageNumber=1&pageSize=10` | Paged actors |
| `GET` | `/api/v1/actors/{id}` | Get one actor |
| `POST` | `/api/v1/actors` | Create an actor |
| `PUT` | `/api/v1/actors/{id}` | Update an actor |

### Reviews

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/v1/movies/{movieId}/reviews` | Paged movie reviews |
| `POST` | `/api/v1/movies/{movieId}/reviews` | Create a review |
| `DELETE` | `/api/v1/reviews/{id}` | Delete a review |

### Reports

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/v1/reports/movies/top5pergenre` | Top five movies for every genre |
| `GET` | `/api/v1/reports/movies/average-ratings` | Average ratings grouped by genre |
| `GET` | `/api/v1/reports/actors/most-active` | Most active actors |
| `GET` | `/api/v1/reports/movies/longest-per-country` | Longest movies by country |
| `GET` | `/api/v1/reports/movies/with-most-reviews` | Movies with the most reviews |
| `GET` | `/api/v1/reports/genres/popular` | Popular genres |

## Response and error handling

The API uses ASP.NET Core typed HTTP results and `ProblemDetails` for failures.

| Status | Meaning |
|---|---|
| `400` | Invalid request or business rule violation |
| `404` | Movie, actor, review, or another resource was not found |
| `409` | Duplicate title or another conflict |
| `401` | Unauthorized operation (if raised by application code) |
| `500` | Unexpected server error |

The global exception handler maps custom exceptions and common framework exceptions to status codes and does not expose internal exception details for unexpected `500` responses.

### Movie business rules

- Titles must be unique, ignoring the ID being updated.
- A release year must be between 1888 and the next calendar year.
- Documentary budgets cannot be negative or exceed 1,000,000.
- Documentaries cannot have more than 10 actors.
- At least one genre is required when creating or updating a movie.
- Director, country, genre, and actor IDs must refer to existing records.

### Background cleanup

`ReviewCleanupBackgroundService` runs immediately at startup and then every ten minutes. It removes old excess reviews for movies older than 20 years, retaining the five newest reviews per movie.

## Testing

Run the complete test suite:

```bash
dotnet test MovieInfo.slnx
```

The test project covers:

- Architecture boundaries and forbidden project dependencies
- Movie service behavior and validation rules
- Review service behavior
- Global exception handling
- API integration flows with `WebApplicationFactory`
- EF Core InMemory persistence

Test dependencies include xUnit v3, Moq, `Microsoft.AspNetCore.Mvc.Testing`, and Coverlet.

## Development notes

- `ImplicitUsings` is disabled; source files explicitly declare required namespaces.
- Domain and application abstractions belong in `MovieInfo.Core` and `MovieInfo.Service.Contracts`.
- `MovieInfo.Data` implements persistence interfaces from the core project.
- Presentation projects should depend on service contracts and DTOs, not repository implementations.
- EF Core uses `AsNoTracking()` for many read operations and `AsSplitQuery()` for queries that load several collections.
- Newtonsoft JSON is used with ASP.NET Core MVC and JSON Patch support.
- API versioning is declared with `[ApiVersion("1.0")]` and routes use `/api/v{version:apiVersion}`.

## Solution commands

```bash
# Restore
 dotnet restore MovieInfo.slnx

# Build
 dotnet build MovieInfo.slnx

# Test
 dotnet test MovieInfo.slnx

# Run the API
 dotnet run --project MovieInfo.API

# Apply migrations
 dotnet ef database update --project MovieInfo.Data --startup-project MovieInfo.API

# Add a migration
 dotnet ef migrations add <MigrationName> --project MovieInfo.Data --startup-project MovieInfo.API
```

## License

No license file is currently included in this repository. Add a license before using or distributing the project outside an educational context.

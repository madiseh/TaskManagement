# Task Management

Production-oriented .NET 8 CRUD sample using Clean Architecture, CQRS, rich domain behavior, and a responsive Blazor Web App.

## Architecture

- `TaskManagement.Domain`: entities and domain enums; no project dependencies.
- `TaskManagement.Application`: CQRS requests/handlers, DTOs, validation, mapping, specifications, repository contracts, and `Result<T>`.
- `TaskManagement.Persistence`: EF Core SQLite context, configurations, generic repository, seed data, and migration.
- `TaskManagement.API`: controllers, Swagger, Serilog, CORS, and global exception middleware.
- `TaskManagement.Blazor`: interactive server-rendered UI that communicates only with the API using `HttpClient`.

Dependencies point inward. Persistence references Domain and Application; API references Application and Persistence. Blazor has no project reference to another layer.

## Packages

MediatR, FluentValidation, AutoMapper, EF Core SQLite, Swashbuckle, and Serilog.

## Run

1. Install the .NET 8 SDK.
2. Run `dotnet restore TaskManagement.sln`.
3. Run `dotnet build TaskManagement.sln --configuration Release`.
4. Start the API: `dotnet run --project src/TaskManagement.API`.
5. Start the UI: `dotnet run --project src/TaskManagement.Blazor`.
6. Open `https://localhost:7102`. Swagger is at `https://localhost:7101/swagger`.

The API applies the checked-in initial migration automatically and creates `taskmanagement.db`. Ten sample tasks are seeded.

## Migrations

```bash
dotnet ef migrations add MigrationName --project src/TaskManagement.Persistence --startup-project src/TaskManagement.API --output-dir Migrations
dotnet ef database update --project src/TaskManagement.Persistence --startup-project src/TaskManagement.API
```

## Structure

```text
src/
  TaskManagement.Domain/
  TaskManagement.Application/
  TaskManagement.Persistence/
  TaskManagement.API/
  TaskManagement.Blazor/
```

## Screenshots

- Dashboard: _add screenshot here_
- Task list: _add screenshot here_
- Create/edit task: _add screenshot here_

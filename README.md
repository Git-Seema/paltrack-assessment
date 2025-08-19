# Lean Angular + .NET Backend (Clean Architecture)

This folder contains a .NET 8 Clean Architecture backend with API, Application, Domain, Infrastructure projects, and xUnit tests.

## Prerequisites

- .NET 8 SDK
- (Optional) EF Core CLI: `dotnet tool install --global dotnet-ef`

## Restore & Run

```bash
cd backend
dotnet restore App.sln
dotnet build App.sln
dotnet run --project Api/Api.csproj
```

- Swagger: http://localhost:53308/swagger (or the port shown in console)
- Seeded user: `demo@demo.com` / `Demo@123`

## Database

- SQLite file: `Api/app.db`
- To add migrations (optional):

```bash
cd backend
dotnet ef migrations add Initial -p Infrastructure/Infrastructure.csproj -s Api/Api.csproj
dotnet ef database update -s Api/Api.csproj
```

## Test

```bash
cd backend/tests/Application.Tests
dotnet test
```

# Library Management API

Simple ASP.NET Core Web API for managing books with JWT-based authentication.

## Prerequisites
- .NET 8 SDK installed: https://dotnet.microsoft.com/download
- SQL Server / LocalDB available (project defaults to LocalDB)
- (Optional) `dotnet-ef` tool for applying migrations: `dotnet tool install --global dotnet-ef`

## Quick start (run locally)
1. Restore packages and build:

   dotnet restore MainService/MainService.csproj
   dotnet build MainService/MainService.csproj

2. Apply database migrations (recommended)

   - If you have `dotnet-ef` installed:

     dotnet ef database update --project MainService --startup-project MainService

   - Or use Visual Studio Package Manager Console (set Default Project to `MainService`):

     Add-Migration InitialCreate
     Update-Database

   If you don't run migrations, the app will attempt to create the database schema at startup (for local/dev only).

3. Run the API:

   dotnet run --project MainService/MainService.csproj

4. Open Swagger UI to explore endpoints (URL printed in console, commonly `https://localhost:5001/swagger`).

## Seeded credentials
- Username: `admin`
- Password: `password123`

These users are created by the seeder at startup (when database is empty).

## Endpoints
- POST `/api/auth/register` — Register user (body: `{ "username": "user", "password": "pass" }`)
- POST `/api/auth/login` — Login (body: `{ "username": "user", "password": "pass" }`) returns `{ "token": "..." }`
- GET `/api/books` — Get books (protected) — supports search & pagination: `?search=term&pageNumber=1&pageSize=10`
- POST `/api/books` — Create book (protected)
- PUT `/api/books/{id}` — Update book (protected)
- DELETE `/api/books/{id}` — Delete book (protected)

## Using the token in Swagger
1. Call `POST /api/auth/login` to get a token.
2. Click the `Authorize` button in Swagger and enter: `Bearer {token}` (including the `Bearer ` prefix).

## Configuration
- `appsettings.json` contains `ConnectionStrings:DefaultConnection` and `Jwt` settings. Change values for production.

## Troubleshooting
- If `dotnet build` fails due to locked files, stop any running instance of the app (Task Manager or `taskkill /IM MainService.exe /F`) and rebuild.
- If EF tools are not available, install the global tool: `dotnet tool install --global dotnet-ef` and ensure your PATH is updated.

## Notes
- `EnsureCreated()` is used for simple local runs but migrations are recommended for production.
- For production, secure `Jwt:Key` and use a proper SQL Server instance.

License: MIT

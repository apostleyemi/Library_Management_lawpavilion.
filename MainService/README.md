# Library Management API

This is a simple ASP.NET Core Web API for managing books with JWT-based authentication.

Features
- Add, view, update, and delete books (protected endpoints)
- User registration and login
- JWT authentication (returns token on login)
- EF Core with SQL Server (LocalDB by default)
- Database seeded with sample books and an admin user
- Search books by title or author: `GET /api/books?search=term`

Seeded credentials
- Username: `admin`
- Password: `password123`

Running the application
1. Ensure .NET 8 SDK is installed.
2. From the solution directory run:

   dotnet run --project MainService/MainService.csproj

3. The API will be available at `https://localhost:5001` (or the port printed in the console).

Database
- The default connection uses LocalDB: `Server=(localdb)\\mssqllocaldb;Database=LibraryDb;Trusted_Connection=True;`
- Change `ConnectionStrings:DefaultConnection` in `appsettings.json` to point to another SQL Server instance.

Endpoints
- POST `/api/auth/register` - Register a user (body: `{ "username": "user", "password": "pass" }`)
- POST `/api/auth/login` - Login (body: `{ "username": "user", "password": "pass" }`) returns `{ "token": "..." }`
- GET `/api/books` - Get all books (requires `Authorization: Bearer <token>`)
- POST `/api/books` - Create book (requires token)
- PUT `/api/books/{id}` - Update book (requires token)
- DELETE `/api/books/{id}` - Delete book (requires token)

Example (login + get books)

1) Login to get token

curl -X POST https://localhost:5001/api/auth/login -H "Content-Type: application/json" -d "{\"username\":\"admin\",\"password\":\"password123\"}"

Response: `{ "token": "eyJ..." }`

2) Use token to call protected endpoint

curl https://localhost:5001/api/books -H "Authorization: Bearer eyJ..."

Notes
- Change the `Jwt:Key` in `appsettings.json` for production.
- The project uses `BCrypt.Net-Next` for password hashing.

Project structure
- `Controllers/` - API controllers
- `Data/` - EF Core DbContext and seeder
- `Dtos/` - DTO classes
- `Models/` - Entity models

License: MIT

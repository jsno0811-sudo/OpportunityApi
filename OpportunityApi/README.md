# Opportunity API

A production-ready ASP.NET Core Web API for managing opportunities with EF Core, JWT authentication, pagination, search, filtering, Swagger documentation, and structured exception handling.

## Features
- CRUD operations for opportunities
- Pagination
- Keyword search on title and description
- Filters by type, country, and funded status
- JWT authentication for protected writes
- Public read operations
- Swagger/OpenAPI documentation
- Repository pattern and service layer
- Global exception handling

## Tech Stack
- ASP.NET Core 10
- Entity Framework Core
- SQLite
- JWT Bearer Authentication
- Swagger/OpenAPI

## Getting Started
1. Restore packages:
   ```bash
   dotnet restore
   ```
2. Apply database migrations:
   ```bash
   dotnet ef database update
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open Swagger UI at:
   ```text
   https://localhost:7001/swagger
   ```

## Authentication
Use the login endpoint to obtain a JWT token:
```http
POST /api/auth/login
{
  "username": "admin",
  "password": "Password123!"
}
```

Then send the token in the Authorization header:
```http
Authorization: Bearer <token>
```

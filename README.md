# Product Management API

## 1. Project Description

Product Management API is a RESTful Web API developed using ASP.NET Core and MySQL. It provides secure product management operations with JWT authentication and follows Clean Architecture principles.

## 2. Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- MySQL 8.0
- Entity Framework Core
- JWT Authentication
- Swagger
- Docker and Docker Compose
- xUnit
- Moq
- WebApplicationFactory
- FluentValidation
- Serilog

## 3. Features

- User Registration and Login
- JWT Access Token Authentication
- Refresh Token Support
- Product CRUD Operations
- API Versioning
- Pagination
- Repository Pattern
- Unit of Work Pattern
- Entity Framework Core
- FluentValidation
- Global Exception Handling
- Structured Logging
- CORS Configuration
- Security Headers
- Response Compression
- Docker Containerization
- Unit and Integration Testing

## 4. Project Architecture

The project follows Clean Architecture with the following layers:

- API: Controllers, Middleware and application configuration.
- Application: Services, DTOs, Interfaces and Validators.
- Domain: Entities and core business models.
- Infrastructure: Database context, repositories and Unit of Work.
- ProductManagement.Tests: Unit and Integration Tests.

## 5. Prerequisites

Install the following software:

- Visual Studio 2026
- .NET 10 SDK
- Docker Desktop
- MySQL 8.0 (if running MySQL separately)
- Git (optional)

## 6. Project Setup Instructions

### Step 1: Open Project Folder

Open the ProductManagement project folder in Visual Studio or terminal.

### Step 2: Restore Packages

dotnet restore

### Step 3: Build Project

dotnet build

### Step 4: Start Docker Containers

Make sure Docker Desktop is running.

docker compose up -d

### Step 5: Check Container Status

docker compose ps

Make sure the API container is running and the database is healthy.

### Step 6: Open Swagger

Open the following URL in your browser:

http://localhost:8080/swagger

## 7. Database Configuration

The project uses MySQL 8.0 as its database.

Database configuration is available in the project's application settings and Docker Compose configuration.

Do not commit real database passwords or secret keys to GitHub.

## 8. API Endpoints

The API uses versioned routes.

Base URL:

http://localhost:8080

Main Product endpoint:

/api/v1/Products


| Method | Operation         |
|--------|-------------------|
| GET    | Get all products  |
| GET    | Get product by ID |
| POST   | Create a product  |
| PUT    | Update a product  |
| DELETE | Delete a product  |

Use Swagger to view the complete endpoint routes and request models.

## 9. Authentication

The API uses JWT authentication.

1. Register a new user.
2. Login using registered credentials.
3. Copy the access token from the response.
4. Click the Authorize button in Swagger.
5. Enter the access token.
6. Execute protected API endpoints.

Refresh token functionality is also implemented.

## 10. Running Tests

Run all tests using:

dotnet test

The test project includes:

- xUnit Unit Tests
- Moq Mocking
- WebApplicationFactory Integration Tests

## 11. Docker Commands

Start containers:

docker compose up -d

Check containers:

docker compose ps

View API logs:

docker compose logs -f api

Stop containers:

docker compose down


## 12. Conclusion

This project demonstrates RESTful API development using ASP.NET Core, Clean Architecture, MySQL, JWT Authentication, Docker, and automated testing.
# Event Platform API

Backend project built with:

- ASP.NET Core (.NET 10)
- Entity Framework Core
- PostgreSQL (Docker)
- Clean architecture (Controller → Service → Data)
- DTO pattern
- Validation & global exception handling

## Architecture

- Controllers: Thin HTTP layer
- Services: Business logic
- Data: EF Core DbContext
- DTOs: API contracts
- Entities: Domain models

## Features

- Events CRUD (GET, POST, GET by ID)
- Validation (title required, future date)
- Global exception handling
- Dockerized PostgreSQL

## Running locally

### 1. Start database
docker compose up -d


### 2. Run API
dotnet run


Swagger:
http://localhost:5169/swagger


## Next Steps

- JWT Authentication
- Role-based authorization
- Flutter frontend client

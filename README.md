# Library Management API

A RESTful library management API built with ASP.NET Core and SQL Server. The application allows administrators to manage users, authors to manage books, and library users to browse and borrow books.

The project follows a layered architecture that separates API endpoints, business logic, data access, entities, and logging to improve maintainability, testability, and extensibility.

## Features

- User registration and management
- User authentication using JWT
- Role management using ASP.NET Core Identity
- Author management
- Book management
- Book borrowing
- Repository-based data access
- Centralized exception handling
- Application logging
- Swagger API documentation
- Integration testing

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 8 | Application framework |
| ASP.NET Core Web API | RESTful API development |
| SQL Server | Relational database |
| Entity Framework Core | Object-relational mapping |
| ASP.NET Core Identity | Identity management |
| JWT | Token-based authentication |
| AutoMapper | Object mapping |
| NLog | Application logging |
| Swagger | API documentation |
| xUnit | Integration testing |
| EF Core InMemory | Test database provider |

## Project Structure

| Project | Responsibility |
|---|---|
| Library.API | API endpoints, middleware, configuration, database migrations, and application startup |
| Library.Entities | Domain entities, request and response models, and database configurations |
| Library.Repository | Repository implementations and data access |
| Library.Services | Business logic and service implementations |
| Library.LoggerService | Application logging |
| LibraryAPI.Integration.Test | API integration tests |
| docs | Project documentation |

## Application Architecture

```mermaid
flowchart TD
    Client[Client / Swagger]
    API[Library.API]
    Services[Library.Services]
    Repository[Library.Repository]
    Entities[Library.Entities]
    Database[(SQL Server)]
    Logger[Library.LoggerService]

    Client --> API
    API --> Services
    Services --> Repository
    Repository --> Entities
    Repository --> Database
    API --> Logger
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Git
- Visual Studio, Visual Studio Code, or JetBrains Rider

### Clone the Repository

```bash
git clone https://github.com/Slimcent/librarymanagementapi.git
cd librarymanagementapi
```

### Environment Configuration

Create a `.env` file in the root of the repository.

```dotenv
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://localhost:5000

ConnectionStrings__sqlConnection=Server=(localdb)\MSSQLLocalDB;Database=LibraryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;

JwtSettings__Secret=REPLACE_WITH_A_SECURE_RANDOM_SECRET
JwtSettings__validIssuer=LibraryAPI
JwtSettings__validAudience=LibraryAPI
JwtSettings__expires=60

SeedSettings__DefaultPassword=REPLACE_WITH_A_STRONG_PASSWORD
```

Update the connection string to match your SQL Server installation. Replace the placeholder JWT secret and default password with secure values.

Environment files are excluded from version control and must not be committed to the repository.

### Restore Dependencies

```bash
dotnet restore LibraryAPI.sln
```

### Restore Local Tools

```bash
dotnet tool restore
```

### Apply Database Migrations

```bash
dotnet tool run dotnet-ef database update --project Library.API --startup-project Library.API
```

### Build the Application

```bash
dotnet build LibraryAPI.sln
```

### Run the Application

```bash
dotnet run --project Library.API --no-launch-profile
```

Swagger is available at:

http://localhost:5000/swagger

## Running Tests

Run all integration tests using:

```bash
dotnet test LibraryAPI.sln
```

The integration tests use independent application factories and isolated InMemory databases. A running SQL Server instance is not required to execute the existing integration tests.

## Project Modernization

The application has been modernized to .NET 8, including:

- Updated framework and NuGet dependencies.
- Improved entity relationships and database configurations.
- Standardized request and response models.
- Environment-based application configuration.
- Improved asynchronous database initialization.
- Isolated integration test environments.

Additional information is available in the [modernization documentation](docs/Modernization.md).

## Contributing

Contributions, suggestions, and improvements are welcome. Create a feature branch and submit a pull request describing the proposed changes.

## Author

Achara Obinna Vincent

[GitHub](https://github.com/Slimcent)

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

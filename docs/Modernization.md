# Library Management API Modernization

## Framework and Dependencies

- Upgraded all six projects to .NET 8.
- Updated Entity Framework Core to 8.0.31.
- Updated authentication, logging, mapping and testing dependencies.
- Removed deprecated and vulnerable dependencies.
- Configured global.json to select a compatible .NET 8 SDK.
- Configured a local EF Core 8.0.31 command-line tool.

## Model Improvements

- Standardized request and response DTO naming.
- Changed ISBN from integer to string.
- Standardized identifier types across entities and responses.
- Updated borrowing records to reference books instead of authors.
- Added explicit borrowing relationship configurations.
- Improved entity configuration and navigation properties.
- Preserved the existing service architecture and business logic,
  except for necessary compatibility changes.

## Database

SQL Server remains the database provider.

The UpdateBookAndBorrowingSchema migration introduces the
updated borrowing relationships and ISBN data type.

Migration safeguards prevent existing borrowing records from
being incorrectly associated with books or authors.

Existing borrowing records require manual mapping before
migration or rollback.

## Environment Configuration

Application settings are loaded from environment variables
or a private .env file located in the solution root.

The .env file is excluded from version control.

Required configuration keys:

- ConnectionStrings__sqlConnection
- JwtSettings__Secret
- JwtSettings__validIssuer
- JwtSettings__validAudience
- JwtSettings__expires
- SeedSettings__DefaultPassword

Existing environment variables take precedence over .env values.

Seeded user passwords are no longer hard-coded.

## Integration Tests

Integration tests use an isolated EF Core InMemory database
and independent configuration.

SQL Server and the private .env file are not required to
provide the integration test settings.

## Verification

- SDK: .NET 8.0.428
- EF Core CLI: 8.0.31
- Build warnings: 0
- Build errors: 0
- Tests passed: 7
- Tests failed: 0
- Tests skipped: 0
- Reported vulnerable packages: 0
- Reported deprecated packages: 0
- Pending EF Core model changes: None
- SQL Server migration script generated successfully.

Both SQL Server migrations were successfully applied and verified locally.

## Build and Test

```sh
dotnet restore LibraryAPI.sln
dotnet build LibraryAPI.sln --no-restore
dotnet test LibraryAPI.sln --no-build --no-restore
```

## Startup and Test Stability

- Corrected asynchronous role and user initialization.
- Ensured database seeding completes before accepting requests.
- Removed shared mutable seeding objects and managers.
- Isolated integration tests using independent application
  factories and InMemory databases.
- Verified all seven integration tests across consecutive runs.

## Local Runtime Verification

- SQL Server LocalDB connection verified.
- Database migrations applied successfully.
- Application startup and Swagger verified.
- User retrieval and JWT authentication verified.
- Successful book retrieval and borrowing verified.
- Environment files excluded from Git.

Existing business logic improvements remain outside the
scope of this modernization.

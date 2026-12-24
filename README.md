# Web API Shop

The backend of an online shop, built as a Web API project with .NET 10. It manages users, products, categories and orders, and includes a small client written in HTML and JavaScript.

## Features

- REST API architecture, documented with OpenAPI
- Layered structure, connected with dependency injection
- SQL Server database, accessed with Entity Framework Core (database first)
- `async`/`await` for all database access, for scalability
- Logging with NLog
- Middleware that logs errors and records requests
- HTTPS enforced with `UseHttpsRedirection`

## Architecture

| Layer | Project | Responsibility |
|---|---|---|
| Application | `web_api` | Controllers, middleware and static files |
| Services | `Services` | Business logic |
| Repositories | `Repositories` | Database access |
| Entities | `Entities` | Classes that represent the database tables |
| DTOs | `DTO` | Objects that the API receives and returns |

A request passes through the layers in this order:

```
Client → Controller → Service → Repository → SQL Server
```

The layers communicate through interfaces, which are registered for dependency injection in `web_api/Program.cs`. This keeps the layers loosely coupled and lets each one be tested separately.

The client-side files are in `web_api/wwwroot`.

### DTOs

DTOs are implemented as `record` types. They make data transfer simple, avoid circular dependencies between entities, and hide properties that should not be exposed, such as the user's password. AutoMapper converts between entities and DTOs, using the maps in `Services/MappingProfile.cs`.

## Database

The project uses SQL Server with Entity Framework Core as the ORM. It follows the database-first approach: the database is created first, and the code is matched to it. The repository contains no migrations, so the database must exist before the application runs.

Request records are the one exception to Entity Framework: `RatingRepository` saves them with a direct ADO.NET command.

## Configuration

Settings are kept in `appsettings` files, according to the environment:

- `appsettings.json`: general settings, including the connection strings
- `appsettings.Development.json`: settings that apply in the development environment

The application uses the connection string named `home`.

## Logging and middleware

- **Logging:** NLog is configured in `web_api/nlog.config` and writes a daily JSON file, `c:\temp\logger-<date>.json`.
- **Error handling:** `ErrorHandlingMiddleware` logs every unhandled error and returns a 500 response without internal details.
- **Request recording:** `RatingMiddleware` records requests to the server in the `RATING` table: host, method, path, referer, user agent and date. HTTP requests are recorded after they are redirected to HTTPS, and Swagger UI pages are not recorded.

## Getting started

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server or LocalDB, with the shop database

### Run

1. Set the `home` connection string in `web_api/appsettings.json` to your database.
2. Run from the repository root:

   ```
   dotnet run --project web_api --launch-profile https
   ```

3. Open one of these addresses:

   | Address | Content |
   |---|---|
   | https://localhost:7286/login.html | The client |
   | https://localhost:7286/swagger | API documentation in Swagger UI |
   | https://localhost:7286/openapi/v1.json | The OpenAPI document |

Swagger UI and the OpenAPI document are available only in the development environment.

### Test

The tests use xUnit and Moq. The integration tests need LocalDB and create their own temporary database.

```
dotnet test web_api.slnx
```

To run only the unit tests:

```
dotnet test web_api.slnx --filter "FullyQualifiedName~UnitTests"
```

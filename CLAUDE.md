# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

Requires the .NET 10 SDK. Run from the repository root.

```
dotnet build web_api.slnx
dotnet run --project web_api --launch-profile https   # https://localhost:7286, http://localhost:5264
dotnet format web_api.slnx                            # style rules are in web_api/.editorconfig (that project only)
dotnet test web_api.slnx
dotnet test web_api.slnx --filter "FullyQualifiedName~UnitTests"   # skip the LocalDB integration tests
```

In Development, Swagger UI is at `/swagger` and the static frontend at `/login.html`.

## Architecture

ASP.NET Core shop backend (users, products, categories, orders) on EF Core and SQL Server, plus a small vanilla JS frontend in `web_api/wwwroot`.

Requests flow `web_api` (controllers) → `Services` → `Repositories` (`AppDbContext`) → SQL Server. `Entities` is shared by all three.

- **DTO mapping happens in the controllers.** Services and repositories take and return entities; controllers convert with AutoMapper's `IMapper`. DTOs are positional records named `XxxDTORequest` / `XxxDTOResponse`.
- **AutoMapper profile** is `MappingProfile` in `Services/MappingProfile.cs` (namespace `EF.Mapping`). Flattened response fields such as `CategoryName` and `UserName` are constructor parameters, so they use `ForCtorParam`, not `ForMember`. They read navigation properties, which repositories must load with `Include`; lazy loading is not enabled.
- **Adding a resource** touches every layer: entity, `DbSet` in `AppDbContext`, repository and service with their interfaces, DTOs, maps in both directions, controller, and the `AddScoped` registrations in `web_api/Program.cs`. A missing registration or map still builds and only fails at runtime, so call the endpoint to verify.
- **Routes are inconsistent:** Products and Categories are under `api/[controller]`; Users, Orders and Password are under `[controller]`. The frontend hardcodes misspelled paths (`/users/loguppost`, `password/check_strengh`), so rename both sides together.
- **Login** (`POST /users/loginpost`) returns 404 for an unknown email and 204 for a wrong password; `login.js` treats only 200 as success. There is no authentication middleware, and passwords are stored and compared as plain text.
- **Middleware order matters** (`web_api/Middlewares`, wired in `Program.cs`): `ErrorHandlingMiddleware` is first, so it catches errors from everything after it. `RatingMiddleware` comes after the HTTPS redirect, so redirected requests are not recorded twice, and before static files, so they are recorded too. It shortens values to the `RATING` column sizes, and a failed save is logged without failing the request.
- **`RatingRepository` uses ADO.NET**, not `AppDbContext`, so it cannot be unit tested with a mocked context.
- **Logging** goes through `ILogger` to NLog, which writes `c:\temp\logger-<date>.json` (`web_api/nlog.config`).

## Tests

The tests are the user's coursework, written with Claude's guidance in the teacher's style; the `write-tests` skill describes it. `Tests/UnitTests` uses xUnit and Moq: repositories get a mocked `AppDbContext` (`ReturnsDbSet` from Moq.EntityFrameworkCore, so every `DbSet` must be `virtual`), services get mocked repositories, and controllers get mocked services with the real `MappingProfile`. `Tests/IntegrationTests` uses `DatabaseFixture` through `IClassFixture`: it creates a uniquely named LocalDB database and deletes it afterwards, and the tests in one class share it.

## Database

`Program.cs` uses the `home` connection string (LocalDB, `shop_proj`); `seminar` in `appsettings.json` is the alternative server. The repository contains no EF migrations. `dotnet ef` needs the `dotnet-ef` tool, with `--project Repositories --startup-project web_api`.

### MCP server

`.mcp.json` starts the read-only `shop-db` MCP server: Data API Builder, pinned in `dotnet-tools.json` (run `dotnet tool restore` after cloning) and configured in `dab-config.json`. It has its own copy of the connection string. A new table or column must be added to `dab-config.json` to be visible. `User.Password` is excluded on purpose.

## Known gaps

Remove entries here as they are fixed.

- `GET /api/products` has paging hardcoded to page 1 (pages are 1-based) with 10 items, and the repository filters are not exposed as query parameters. Pass an empty array, not null, for `categoryIds`.
- `PUT /users/{id}` accepts a weak password and returns 500 for an unknown id.

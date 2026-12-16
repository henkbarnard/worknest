# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

@AGENTS.md

AGENTS.md holds the coding conventions (vertical slices, one type per file, no MediatR, XML docs, global CSS only). This file adds commands, the runtime architecture, and corrections where AGENTS.md has drifted from the code.

## Commands

.NET 10 solution orchestrated by .NET Aspire (`aspire.config.json` points at the AppHost). Requires a local SQL Server Express instance (`localhost\SQLEXPRESS`, database `Workspace`, Windows auth).

```bash
dotnet build WorknestV2.sln
dotnet run --project WorknestV2.AppHost          # or `aspire run`; starts API + Web with the Aspire dashboard
dotnet run --project WorknestV2.ApiService       # API alone; Swagger UI at /swagger in Development
dotnet test WorknestV2.Tests
dotnet test WorknestV2.Tests --filter "FullyQualifiedName~ProjectControllerTests.CreateProject_WithValidData_ReturnsCreatedProject"
```

- Tests use MSTest with the Microsoft.Testing.Platform runner (`EnableMSTestRunner`).
- `ProjectControllerTests` uses `WebApplicationFactory<ApiEntryPoint>` against the **real** SQL Server database from `Program.cs` (no in-memory DB, no cleanup), so it needs SQL Express running and leaves rows behind.
- `WebTests` boots the whole Aspire AppHost via `DistributedApplicationTestingBuilder`.
- `WorkNest.Tests/` is a stray Aspire test project that is **not** in `WorknestV2.sln`; `WorknestV2.Tests` is the real test project.
- `ApiEntryPoint` (bottom of ApiService `Program.cs`) exists only as the `WebApplicationFactory` anchor type; keep it.

## Architecture

Three runtime pieces, wired in `WorknestV2.AppHost/AppHost.cs`:

- **`apiservice`** (`WorknestV2.ApiService`): ASP.NET Core controllers + EF Core + Identity. Owns the database.
- **`webfrontend`** (`WorknestV2.Web`): Blazor Server UI. Has **no database access**; it talks to the API over HTTP using typed `HttpClient`s with base address `https+http://apiservice` (Aspire service discovery). Running Web without the AppHost will not resolve that address.
- **`WorknestV2.ServiceDefaults`**: shared OpenTelemetry, health checks (`/health`, `/alive`), resilience and service discovery; both apps call `AddServiceDefaults()` / `MapDefaultEndpoints()`.

### Request flow for a feature

`Razor page` → `Web/Services/{Entity}Service` (HttpClient) → `ApiService/Controllers/{Entity}Controller` → `Features/{Entity}/.../{UseCase}Handler` → `ApplicationDbContext`.

- Handlers return `Result` / `Result<T>` (`Shared/Results/`); they catch exceptions and return `Failure(message)` rather than throwing. Controllers translate results to HTTP (`CreatedAtAction`, `NotFound`, `BadRequest`).
- Every handler must be registered by hand with `builder.Services.AddScoped<...Handler>()` in ApiService `Program.cs`; there is no assembly scanning.
- Web services also return a (separate) `Result` type and are registered with `AddHttpClient<IXService, XService>` in Web `Program.cs`.
- DTOs are **duplicated**, not shared: the API's live in `Features/{Entity}/Dto/`, the Web's copies in `WorknestV2.Web/Dtos/`. A contract change must be made in both places. Some commands are bound directly from the request body (e.g. `CreateTicketCommand`).
- Adding a feature therefore also means: a controller action, handler registration in API `Program.cs`, Web DTO copies, and a Web service method (plus `AddHttpClient` registration for a new service).

### Database schema (no EF migrations)

- On API startup `SeedData.InitializeAsync` runs `Database.EnsureCreatedAsync()`, then the idempotent raw-SQL upgraders `TicketTypeSchemaUpgrade` and `TicketKeySchemaUpgrade` (in that order; the second depends on the first), then seeds sample data only if `Projects` is empty.
- `EnsureCreated` never alters existing tables. When changing the schema of an existing entity, add an idempotent upgrade step in the same style (`IF COL_LENGTH(...) IS NULL ALTER TABLE ...`) and call it from `SeedData.InitializeAsync`, or existing developer databases will break. `migration.sql` / `migrationlog.txt` are leftovers from an abandoned migrations attempt.
- Entity mappings live in `Shared/Data/Configurations/*EntityConfiguration.cs`. Project, Sprint and Ticket use `RowVersion` concurrency tokens and soft delete (`DeletedAt`).
- Ticket types have fixed ids from `TicketTypeSeed` (seeded via `HasData`); `TicketTypeSeed.TaskId` is the default type.
- Ticket identifiers like `ECOM-12` = project `Code` + per-project ticket `Number` (`Shared/Projects/TicketKey.cs`, `ProjectCode.cs`). Project codes are unique forever, including for soft-deleted projects.
- Per-project settings (statuses, priorities, severities, story point scale) are JSON values on `ProjectConfiguration`, exposed via `ConfigurationController`.

## Where AGENTS.md is out of date

- The UI theme is a Material 3-style **light/dark** design (`--md-*` tokens in `app.css`, toggled by `wwwroot/js/theme.js` with the initial theme set inline in `App.razor`), not a dark-only theme.
- There is no `LandingLayout` and no authentication/`[Authorize]` in the Web app yet; only `MainLayout` exists. Identity is configured in the API for the user store only.
- Web service files currently keep the interface and implementation together (e.g. `ProjectService.cs`), despite the one-type-per-file rule.
- `SEED_DATA_SUMMARY.md` mentions `MigrateAsync`; the code uses `EnsureCreatedAsync` as described above.

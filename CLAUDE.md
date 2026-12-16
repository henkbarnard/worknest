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

### Database schema (EF Core migrations)

- The schema is managed by EF Core migrations in `WorknestV2.ApiService/Shared/Data/Migrations/`. On API startup `SeedData.InitializeAsync` runs `LegacyDatabaseBaseline.ApplyAsync`, then `Database.MigrateAsync()` (which also creates the database if missing), then seeds sample data only if `Projects` is empty.
- To change the schema: edit the entity/configuration, then from `WorknestV2.ApiService` run `dotnet ef migrations add <Name> --output-dir Shared/Data/Migrations --namespace WorknestV2.ApiService.Shared.Data.Migrations` (install the tool with `dotnet tool install --global dotnet-ef`). Restart the API or run `dotnet ef database update` to apply. `ApplicationDbContextFactory` lets the tools build the context without starting the host. Check with `dotnet ef migrations has-pending-model-changes`.
- `LegacyDatabaseBaseline` handles developer databases created by the old `EnsureCreated` startup: if `AspNetUsers` exists but `InitialCreate` is not in `__EFMigrationsHistory`, it runs the old idempotent upgraders (`TicketTypeSchemaUpgrade`, then `TicketKeySchemaUpgrade`) to reach the `InitialCreate` shape and records `InitialCreate` as applied. Do not add new schema changes to those upgraders; add a migration.
- Entity mappings live in `Shared/Data/Configurations/*EntityConfiguration.cs`. Project, Sprint and Ticket use `RowVersion` concurrency tokens and soft delete (`DeletedAt`).
- Ticket types have fixed ids from `TicketTypeSeed` (seeded via `HasData`); `TicketTypeSeed.TaskId` is the default type.
- Ticket identifiers like `ECOM-12` = project `Code` + per-project ticket `Number` (`Shared/Projects/TicketKey.cs`, `ProjectCode.cs`). Project codes are unique forever, including for soft-deleted projects.
- Per-project settings (statuses, priorities, severities, story point scale) are JSON values on `ProjectConfiguration`, exposed via `ConfigurationController`.

## Where AGENTS.md is out of date

- The UI theme is a Material 3-style **light/dark** design (`--md-*` tokens in `app.css`, toggled by `wwwroot/js/theme.js` with the initial theme set inline in `App.razor`), not a dark-only theme.
- There is no `LandingLayout` and no authentication/`[Authorize]` in the Web app yet; only `MainLayout` exists. Identity is configured in the API for the user store only.
- Web service files currently keep the interface and implementation together (e.g. `ProjectService.cs`), despite the one-type-per-file rule.

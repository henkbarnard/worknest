# Worknest — Agent Instructions

## Project Overview

Worknest is a **Blazor Server** app using **.NET 10**, **Vertical Slice Architecture**, **.NET Identity**, and a **SQL Server Express** database. The domain centers around a **backlog tickets and sprint planning system** with full CRUD operations.

Solution projects:

- `WorknestV2.ApiService/` — backend: features (vertical slices), EF Core `ApplicationDbContext`, Identity, seed data, `Program.cs`
- `WorknestV2.Web/` — Blazor Server UI: pages, layouts, `wwwroot/app.css`
- `WorknestV2.ServiceDefaults/` — shared service defaults

## Architecture Conventions

### Vertical Slice Architecture

- All feature code lives under `WorknestV2.ApiService/Features/{Entity}/`
- Commands live under `Features/{Entity}/Commands/{UseCase}/` (e.g., `Commands/CreateTicket/`)
- Queries live under `Features/{Entity}/Queries/{UseCase}/` (e.g., `Queries/ListSprints/`)
- Each use case (Create, List, GetById, Update, Delete) gets its own subfolder
- DTOs live in `Features/{Entity}/Dto/`
- Entity classes do **not** live in features; they live in `WorknestV2.ApiService/Shared/Entities/`

### CQRS and Mediator

- Commands and queries are plain classes. Do **not** use MediatR, `IRequest`, or any mediator library
- Handlers are plain classes that are injected and called directly

### Individual Files — One Type Per File

Every single type MUST be in its own file. Never combine multiple classes, records, or interfaces in one file:

- **Commands** — `{UseCase}Command.cs` (e.g., `CreateTicketCommand.cs`)
- **Queries** — `{UseCase}Query.cs` (e.g., `ListSprintsQuery.cs`)
- **Handlers** — `{UseCase}Handler.cs` (e.g., `CreateTicketHandler.cs`)
- **DTOs** — `{Name}Dto.cs` (e.g., `TicketDto.cs`, `CreateTicketDto.cs`)
- **Entities** — `{Entity}.cs` (e.g., `Ticket.cs`)
- **Interfaces** — `I{Name}.cs`
- **Result types** — `Result.cs`, `ResultT.cs`

### Dependency Injection

- ALWAYS use constructor injection for dependencies (use `@inject` in Razor components)
- Register services in `WorknestV2.ApiService/Program.cs` or via extension methods
- Use `ApplicationDbContext` (in `WorknestV2.ApiService/Shared/Data/`) for data access in handlers

## XML Summary Comments

Add XML summary comments (`/// <summary>`) to:

- All public classes and interfaces
- All public methods and properties that aren't self-explanatory
- Handler classes (describe what the handler does)
- Entity properties
- DTO properties where the name isn't self-documenting

Do NOT add XML comments to:

- Private fields that are clearly named
- Simple property getters/setters with obvious names

## UI Conventions

- All CSS goes in the **global** `WorknestV2.Web/wwwroot/app.css` file — NO CSS isolation files
- Follow the existing dark theme design tokens (CSS custom properties in `:root`)
- Blazor pages live in `WorknestV2.Web/Components/Pages/{Entity}/` and use `@rendermode InteractiveServer` for server-side interactivity
- Use `@attribute [Microsoft.AspNetCore.Authorization.Authorize]` for protected pages
- Use the `LandingLayout` for public pages and `MainLayout` for authenticated pages
- Forms use `EditForm` with `DataAnnotationsValidator`
- Loading states show a spinner; empty states show a descriptive message
- Destructive actions (delete) use a JavaScript `confirm()` dialog before executing

## Naming Conventions

- **Files** — PascalCase matching the type name
- **CSS classes** — kebab-case (e.g., `ticket-card`, `btn-primary`, `form-input`)

## Database

- SQL Server Express, configured in `WorknestV2.ApiService/Program.cs` via `options.UseSqlServer(...)`
- Connection string name: `DefaultConnection`; falls back to `localhost\SQLEXPRESS`, database `Workspace`
- `ApplicationDbContext` (in `WorknestV2.ApiService/Shared/Data/`) extends `IdentityDbContext<ApplicationUser>`
- Add new `DbSet<T>` properties to `ApplicationDbContext` for new entities
- `SeedData.InitializeAsync()` (in `WorknestV2.ApiService/Shared/Data/SeedData.cs`) populates sample data on startup

## When Adding a New Feature

1. Create entity in `WorknestV2.ApiService/Shared/Entities/`
2. Create DTOs in `Features/{Entity}/Dto/`
3. Create use case folders under `Features/{Entity}/Commands/` or `Features/{Entity}/Queries/`, each with its Command or Query and Handler
4. Add `DbSet<T>` to `ApplicationDbContext`
5. Add seed data if needed
6. Create Blazor pages under `WorknestV2.Web/Components/Pages/{Entity}/`
7. Add navigation links in `WorknestV2.Web/Components/Layout/NavMenu.razor`
8. Add styles to `WorknestV2.Web/wwwroot/app.css`

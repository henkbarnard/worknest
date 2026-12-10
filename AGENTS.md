# Blazor AI Starter Kit — Agent Instructions

## Project Overview

This is a **Blazor Server** app using **.NET 10**, **Vertical Slice Architecture**, a **CQRS**, **.NET Identity**, and **EF Sql Express** database. The domain centers around a **Backlog tikcets and sprint planning system** with full CRUD operations. 

## Architecture Conventions

### Vertical Slice Architecture

- All feature code lives under `Features/{Entity}/{UseCase}/`
- Each use case (Create, GetAll, GetById, Update, Delete) gets its own subfolder
- The entity class lives in `Features/{Entity}/Entity/`
- DTOs live in `Features/{Entity}/Dto/`

### Individual Files — One Type Per File

Every single type MUST be in its own file. Never combine multiple classes, records, or interfaces in one file:

- **Commands** — `{UseCase}Command.cs` (e.g., `CreateVideoGameCommand.cs`)
- **Queries** — `{UseCase}Query.cs` (e.g., `GetAllVideoGamesQuery.cs`)
- **Handlers** — `{UseCase}Handler.cs` (e.g., `CreateVideoGameHandler.cs`)
- **DTOs** — `{Name}Dto.cs` (e.g., `BugDto.cs`, `CreateBugDto.cs`)
- **Entities** — `{Entity}.cs` (e.g., `Bug.cs`)
- **Interfaces** — `I{Name}.cs`
- **Result types** — `Result.cs`, `ResultT.cs`

### Dependency Injection

- ALWAYS use constructor injection for dependencies (use `@inject` in Razor components)
- Register services in `Program.cs` or via extension methods
- Use `ApplicationDbContext` for data access in handlers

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

- All CSS goes in the **global** `wwwroot/app.css` file — NO CSS isolation files
- Follow the existing dark theme design tokens (CSS custom properties in `:root`)
- Blazor pages use `@rendermode InteractiveServer` for server-side interactivity
- Use `@attribute [Microsoft.AspNetCore.Authorization.Authorize]` for protected pages
- Use the `LandingLayout` for public pages and `MainLayout` for authenticated pages
- Forms use `EditForm` with `DataAnnotationsValidator`
- Loading states show a spinner; empty states show a descriptive message
- Destructive actions (delete) use a JavaScript `confirm()` dialog before executing

## Naming Conventions

- **Files** — PascalCase matching the type name
- **CSS classes** — kebab-case (e.g., `game-card`, `btn-primary`, `form-input`)

## Database

- Uses Sql express (configured in `Program.cs`)
- `SeedData.InitializeAsync()` populates sample data on startup
- `ApplicationDbContext` extends `IdentityDbContext<ApplicationUser>`
- Add new `DbSet<T>` properties for new entities

## When Adding a New Feature

1. Create entity in `Features/{Entity}/Entity/`
2. Create DTOs in `Features/{Entity}/Dto/`
3. Create use case folders with Command/Query and Handler
4. Add `DbSet<T>` to `ApplicationDbContext`
5. Add seed data if needed
6. Create Blazor pages under `Components/Pages/{Entity}/`
7. Add navigation links in `NavMenu.razor`
8. Add styles to `wwwroot/app.css`

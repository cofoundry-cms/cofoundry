# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Cofoundry is an open-source .NET CMS and application framework. It targets **net10.0** with nullable reference types and implicit usings enabled.

## Build & Test Commands

The build system uses [Bullseye](https://github.com/adamralph/bullseye) via `eng/Cofoundry.Build/Program.cs`:

```bash
# Build the solution (includes init + clean + version patching)
dotnet run --project eng/Cofoundry.Build -- build

# Build and run all tests
dotnet run --project eng/Cofoundry.Build -- test

# Quick build (no version patching, Debug config)
dotnet build

# Run all tests directly
dotnet test

# Run a single test project
dotnet test test/Cofoundry.Domain.Tests

# Run a specific test by filter
dotnet test test/Cofoundry.Domain.Tests --filter "FullyQualifiedName~MyTestClass"
```

Integration tests in `Cofoundry.Domain.Tests` use **Testcontainers** (SQL Server via Docker). Docker must be running. For long-lived containers during development, use `docker compose -f test/docker-compose.test.yml up -d`.

## Architecture

### Layer Structure

- **Cofoundry.Core** — Low-level utilities: DI container, caching, configuration, validation, mail, Entity Framework helpers, JSON, message aggregation
- **Cofoundry.Domain** — Business logic and data access using CQS pattern. Contains the CQS framework itself (`CQS/`) and domain features (`Domain/`)
- **Cofoundry.Web** — ASP.NET Core integration for content delivery (no admin)
- **Cofoundry.Web.Admin** — Admin panel UI and API controllers
- **Cofoundry.Plugins.*** — Optional plugin packages (Azure, ImageSharp, SkiaSharp, MailKit, SendGrid, Hangfire, etc.)

### CQS (Command Query Separation)

The core architectural pattern. Located in `src/Cofoundry.Domain/CQS/`:

- **Commands**: `ICommand` + `ICommandHandler<TCommand>` — represent write operations
- **Queries**: `IQuery<TResult>` + `IQueryHandler<TQuery, TResult>` — represent read operations
- Both handlers receive an `IExecutionContext` (user context, timestamp)
- Executed via `ICommandExecutor` / `IQueryExecutor` or through `IDomainRepository`

### ContentRepository

`IContentRepository` / `IAdvancedContentRepository` provide a fluent API over the CQS system. Each domain feature extends these via extension methods (e.g. `ContentRepositoryPageExtensions.cs`).

### Domain Feature Organization

Each feature in `src/Cofoundry.Domain/Domain/{Feature}/` follows a consistent structure:
- `Bootstrap/` — DI registration (`IDependencyRegistration` implementations)
- `Commands/` — Command classes and handlers
- `Queries/` — Query classes and handlers
- `ContentRepository*` or `ContentRepositoryExtensions/` — Fluent API wrappers
- `Models/`, `Services/`, `Factories/`, `Repositories/`, `Permissions/`, `Caches/`, `Validators/`

Features include: Pages, CustomEntities, Users, Roles, Assets, ImageAssets, DocumentAssets, PageDirectories, PageTemplates, Settings, UserAreas, and more.

### Dependency Injection

Classes implementing `IDependencyRegistration` (in `Cofoundry.Core.DependencyInjection`) are auto-discovered at startup. Each feature has a `Bootstrap/` folder with its registration class. Internal implementations live in `Cofoundry.Domain.Internal` namespace.

## Code Style

Enforced via `.editorconfig`:
- File-scoped namespaces
- `var` everywhere
- Private fields: `_camelCase`
- Constants: `PascalCase`
- Always use braces (no single-line `if` without braces)
- No throw expressions
- No primary constructors (IDE0290 silenced)
- Namespace does not need to match folder structure (IDE0130 disabled)

## Testing

- **xUnit v3** with `FluentAssertions` and `NSubstitute`
- Test projects mirror source structure: `test/Cofoundry.{Layer}.Tests/`
- `Cofoundry.Domain.Tests.Shared` contains shared mocks and test utilities
- Integration tests use `IntegrationTestApplication` fixture with `SeededEntities` for pre-seeded test data and `TestDataHelper` for creating test entities
- Unit tests and integration tests coexist in the same test projects

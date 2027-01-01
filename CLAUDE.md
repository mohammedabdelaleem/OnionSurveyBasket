# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

SurveyBasket is an ASP.NET Core Web API for creating polls, voting on them, and viewing results. It targets **net11.0** (the README's ".NET 9" is outdated) and uses SQL Server via EF Core.

## Commands

Run from the repository root:

```bash
dotnet build OnionSurveyBasket.sln
dotnet run --project SurveyBasket.API --launch-profile https   # https://localhost:7260, API docs UI at /scalar/v1

# EF Core: migrations live in PersistanceLayer, the startup project is the API
dotnet ef migrations add <Name> --project PersistanceLayer --startup-project SurveyBasket.API --output-dir Data/Migrations
dotnet ef database update --project PersistanceLayer --startup-project SurveyBasket.API
dotnet ef migrations has-pending-model-changes --project PersistanceLayer --startup-project SurveyBasket.API
```

There are no test projects and no lint configuration.

Running needs a local SQL Server with two databases, from the connection strings `DefaultConStr` (app data) and `HangfireConnection` (background jobs). EF migrations only cover the first. Hangfire does not create its database, so `SurveyBasketJobs` must already exist.

## Architecture

The solution is an onion architecture, refactored from a single `SurveyBasket.API` project. The target dependency diagram is `docs/onion-architecture-reference.png`. Project references follow it:

```
SurveyBasket.API  -> PersistanceLayer, PresentationLayer
PersistanceLayer  -> ServiceLayer
PresentationLayer -> ServiceAbstractionLayer
ServiceLayer      -> ServiceAbstractionLayer, DomainLayer
ServiceAbstractionLayer -> Shared
```

- **DomainLayer**: entities, plus the `IUnitOfWork` / `IGenericRepository<T>` contracts.
- **Shared**: request/response DTOs with their FluentValidation validators alongside, `Result`/`Error`, and constants. It must not depend on EF Core, which is why the query-executing `PaginationHelper` is in ServiceLayer while `PaginationList` is here.
- **ServiceAbstractionLayer**: service interfaces, expressed only in Shared types. Controllers cannot see entities or service implementations.
- **ServiceLayer**: service implementations, `*Errors` catalogs, JWT generation, Mapster mappings, email.
- **PersistanceLayer** (the misspelling is the real name): `AppDbContext`, entity configurations, migrations, repository implementations.
- **PresentationLayer**: controllers, permission authorization, global exception handler. Controllers are loaded into the host through `AddApplicationPart`.
- **SurveyBasket.API**: composition root only. `DependencyInjection.AddDependencies` calls each layer's own `Add*Services` extension, then configures JWT bearer, CORS, rate limiting, Hangfire, health checks, versioning and OpenAPI. It also holds the email HTML `Templates/`, which are read relative to the current working directory.

New services are registered in `ServiceLayer/DependencyInjection.cs`, not in the API project. Each project has a `GlobalUsings.cs` that supplies most namespaces.

### Request flow

1. Controllers call a service interface and translate the returned `Result`/`Result<T>`: success becomes `Ok`/`NoContent`/`CreatedAtAction`, failure becomes `result.ToProblem()`.
2. Services return expected failures as `Result.Failure(XxxErrors.Something)`. The HTTP status code is carried on the `Error` itself. Exceptions are left for `GlobalExceptionHandler`, which returns a 500.
3. Services access data through `_unitOfWork.GetRepository<T>()`. `Query()` exposes `IQueryable`, so services compose EF LINQ and Mapster `ProjectToType<>` directly. Repositories never save; call `_unitOfWork.SaveChangesAsync`.

### Cross-cutting behavior

- **Auditing**: `AppDbContext.SaveChangesAsync` fills created/updated-by fields on `AuditableEntity` from the current user's JWT. `ExecuteUpdateAsync`/`ExecuteDeleteAsync` bypass this.
- **Delete behavior**: `OnModelCreating` switches cascade foreign keys to `Restrict`.
- **Permissions**: `[HasPermission(Permissions.X)]` uses the permission string as a policy name, created on demand by `PermissionAuthorizationPolicyProvider` and checked against `permissions` claims in the JWT. Changes to a role's permissions therefore only show up in newly issued tokens.
- **Adding a permission**: `Permissions.GetAllPermissions()` reflects over the constants, and `RoleClaimConfigurations` seeds them to the admin role with IDs based on declaration order. Adding a constant requires a migration, and inserting one in the middle shifts the seeded IDs of those after it.
- **API versioning**: selected with the `x-api-version` header (default 1), not the URL. Controllers declare v1 (deprecated) and v2; actions that differ use `[MapToApiVersion]`.
- **Caching**: `QuestionService` caches available questions per poll in `HybridCache` under `availableQuestions-{pollId}`. Anything that changes a poll's questions or answers must remove that key. `ICacheService`/`CacheService` is unused and not registered.
- **Background jobs**: emails are queued through Hangfire (dashboard at `/jobs`). `Program.cs` registers a daily job that emails members about polls starting that day.

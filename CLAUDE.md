# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

GoFit is a workout-tracking application with a .NET solution (Clean Architecture) and an Angular client.

- `src/GoFit.Domain` — entities, enums, and authorization constants. No dependencies on other layers.
- `src/GoFit.Application` — CQRS commands/queries (MediatR), DTOs, validators, repository interfaces. Depends on Domain only.
- `src/GoFit.Infrastructure` — EF Core `DbContext`s, entity configurations, migrations, repository implementations. Depends on Application + Domain.
- `src/GoFit.Api` — FastEndpoints HTTP endpoints, auth/identity wiring, `Program.cs` composition root.
- `src/GoFit.Hangfire` — recurring background jobs.
- `src/client` — Angular 18 workspace with two apps, `admin` and `athlete`, plus shared code (standalone components, Angular Material, Tailwind).
- `tests/GoFit.Api.UnitTests` — xUnit + Moq tests for validators, handlers, authorizers and pipeline behaviours.

## Common commands

### Backend (.NET, targets net10.0, SDK pinned via `global.json`)

```
dotnet build GoFit.sln                                   # build everything
dotnet test tests/GoFit.Api.UnitTests                    # run all backend tests
dotnet test tests/GoFit.Api.UnitTests --filter "FullyQualifiedName~CreateExerciseCommandValidatorTests"  # single test class
dotnet run --project src/GoFit.Api                        # run the API (applies EF migrations + seeds on startup)
```

The API needs SQL Server databases for `GoFitDb`, `IdentityDb` and `HangfireDb`, plus a JWT `Token:Key`. None of these are committed: copy `src/GoFit.Api/appsettings.Local.example.json` to `appsettings.Local.json` (gitignored) and fill it in, then run with `ASPNETCORE_ENVIRONMENT=Local`. Migrations for `GoFitDbContext` are applied and the db seeded automatically in `AddInfrastructureServices`; `AppIdentityDbContext` migrations and role/admin seeding run in `Program.cs` on startup.

### Frontend (`src/client`, Angular 18)

```
npm install
npm run start:athlete   # ng serve athlete -> https://localhost:4200
npm run start:admin     # ng serve admin   -> https://localhost:4201
npm run build:athlete   # ng build athlete (build:admin for the admin app)
npm run test:athlete    # Karma/Jasmine (test:admin for the admin app)
```

- The dev servers use HTTPS with the certificates in `src/client/ssl/`.
- In development, `src/shared/environments/environment.development.ts` points both apps at the API on `https://localhost:7029/api/`. The production `environment.ts` uses the relative `api/`.
- CORS origins come from `Cors:AllowedOrigins` in `src/GoFit.Api/appsettings.json`, which lists ports 4200 and 4201.

## Architecture

### Request flow (backend)

Each feature follows the same path: **FastEndpoints endpoint → MediatR command/query → repository → EF Core**.

- Endpoints are split by audience under `src/GoFit.Api/Endpoints/`:
  - `Common/<Feature>/`: account, profile, exercise reads. No group; routes sit directly under `/api`.
  - `Athlete/<Feature>/`: `Group<AthleteGroup>()`, routes under `/api/athlete`, Athlete role only.
  - `Admin/<Feature>/`: `Group<AdminGroup>()`, routes under `/api/admin`, Admin role only.
  - Routes are kebab-case plurals (e.g. `athlete/workout-plans/{id}`).
  - Modules only route, gate the audience and shape screen responses (e.g. `athlete/workout-trackings/{id}/screen`). Business rules stay in Application.
- Endpoints derive from `BaseEndpoint<TRequest, TResponse>` or `BaseEndpointWithoutRequest<TResponse>`. These bases use `ResultFailureMapper` to turn a `Result<T>` (`src/GoFit.Application/Common/Result.cs`) into a response:
  - success → `200`, or `404` (`204` when `NullResultIsNotFound` is false);
  - `UnauthenticatedException` → `401`;
  - `ForbiddenException` → `403`;
  - `ValidationException` → `400`;
  - anything else → `500`.
- `Result<T>` is a struct with implicit conversions from `TValue` and `Exception` — handlers return either directly rather than throwing/catching explicitly.
- Commands/queries live under `src/GoFit.Application/EntitiesActions/<Feature>/{Commands,Queries,Dtos,Validators}/`. Each command/query file typically defines the `IRequest`/handler pair together (e.g. `CreateExerciseCommand` + `CreateExerciseCommandhandler` in one file).
- Validators are FluentValidation classes, picked up automatically. `AuthorizationBehaviour` and then `ValidationBehaviour` are registered open-generic, so a new command needs no registration.
- The caller comes from `ICurrentActor` (the token's `uid` claim), never from a request property.
  - Mark a request `IRequireActor` or `IRequireAthlete` to get 401/403 before the handler runs.
  - Resource rules (ownership) are `IRequestAuthorizer<TRequest>` implementations.
- List queries page with `BaseFilters` (`src/GoFit.Application/Models/BaseFilters.cs`) and return `PaginatedResult<T>`:
  - `BaseFilters` clamps `PageNumber` to at least 1 and `PageSize` to 1–50, and exposes `Skip`.
  - Declare a list query as a **non-positional** record with `init` properties, e.g. `record GetUsersQuery : BaseFilters, IRequest<...>`. FastEndpoints binds query-string values only through property setters, so constructor parameters are silently ignored. A request type with no settable property fails at runtime with a 500.
- Repositories implement interfaces from `GoFit.Application/Interfaces/` and are registered in `GoFit.Infrastructure/ConfigureService.cs`. Most extend `BaseRepository<T>` (`src/GoFit.Infrastructure/Repositories/BaseRepository.cs`) for CRUD; feature-specific queries are added as `protected` `GetAsync`/`ListAsync` overloads using expressions + optional `Include` delegates.

### Two databases

The app talks to **two separate SQL Server databases** via **two separate `DbContext`s**, both configured in `GoFit.Infrastructure/ConfigureService.cs`:
- `GoFitDbContext` (`GoFitDb`) — domain data: exercises, workouts, workout plans, tracking, athletes.
- `AppIdentityDbContext` (`IdentityDb`) — ASP.NET Core Identity users/roles.

### Authorization

Permission-based, not just role-based:
- `AppPermissions` (`src/GoFit.Domain/Authorization/AppPermissions.cs`) defines fine-grained permission string constants (e.g. `exercise:create`).
- `RolePermissions` (`src/GoFit.Domain/Authorization/RolePermissions.cs`) is the single map from role → permissions; adding a role only requires a constant in `AppRoles` plus an entry here.
- `PermissionClaimsTransformation` (`src/GoFit.Api/Authorization/`) turns a user's role into permission claims at sign-in.
- Endpoints declare required permissions via `Permissions(...)` in `Configure()` (FastEndpoints), not `[Authorize(Roles=...)]`.
- Auth is JWT-based but the token is delivered in a per-app cookie, `access_token_athlete` or `access_token_admin` (`src/GoFit.Api/Authorization/AuthCookie.cs`). Both apps share a host and cookies ignore the port, so each app's `auth.interceptor.ts` sends `X-GoFit-App: <APP_ROLE>` along with `withCredentials: true`.
  - `IdentityServiceExtension` reads only that app's cookie; with no header, the request is anonymous.
  - Login returns 403 unless the user has the app's role, and the token it issues carries only that role.
  - `account/user-info` and `account/logout` also act on the calling app only, so the two apps keep separate sessions. The client mirrors backend permission strings in `src/client/src/shared/constants/permissions.ts` and gates routes with `permissionGuard(...)` in each app's `app.routes.ts`.

### Frontend structure

One Angular workspace in `src/client` with two apps that mirror the API's audiences. Each app uses standalone components.

- `projects/athlete/src/app/` — the Athlete app:
  - `features/`: workout plans (list, create, details, edit), workouts, the active workout, history, profile, account registration and home.
  - `core/services/`: services that call `/api/athlete/...`.
- `projects/admin/src/app/` — the Admin app:
  - `features/`: exercise list, details and `exercise-form` (create and edit), permission management with the users list, account and home.
  - `core/services/`: services that call `/api/admin/...`.
- `src/shared/` — code both apps import through the `@gofit/shared/*` path alias (set in each app's `tsconfig.app.json`):
  - `components/` — login, confirm dialog, not-found, forbidden, server-error, text input.
  - `services/` — `account.service.ts` holds the current user and permissions; also the read-only `exercise.service.ts`, `busy.service.ts`, `snackbar.service.ts`.
  - `interceptors/` (`auth`, `error`, `loading`), wired by `provideGoFitHttp()` in `http/provide-gofit-http.ts`.
  - `guards/`, `constants/` (permissions, roles, `APP_ROLE`), `models/`, `environments/`.

How the apps behave:
- Each app provides an `APP_ROLE` token in its `app.config.ts`. `permissionGuard` and the shared login reject a user with the other role.
- Bootstrap runs `InitService.init()` via `APP_INITIALIZER`, so session and permission state is ready before the first render.
- The error interceptor:
  - turns a 400 with validation errors into a thrown `string[]`; forms show these, and other callers snackbar them;
  - sends GET 404s to `/not-found`;
  - snackbars a 404 from any other method.

## Git

**Never create a git commit.**

The user controls commits.

Never use destructive Git operations that discard user work, such as resetting, reverting, cleaning, or overwriting unrelated changes, unless explicitly instructed.

Assume the working tree may contain intentional uncommitted changes.

Do not modify unrelated user changes.
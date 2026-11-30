# .net-project-setup

Template .NET 10 solution that follows the **moris-study-api** architecture: a modular monolith where every module lives in
one **Shared** library and is exposed through two hosts — an **App API** (`api/app/...`) and a **BackOffice API**
(`api/backoffice/...`) — orchestrated locally by **.NET Aspire**. It ships with a single module, **Identity**, holding one `User` model.

## Layout

```
src/
  ProjectSetup.slnx
  ProjectSetup.AppHost/            # Aspire: PostgreSQL + both APIs
  ProjectSetup.ServiceDefaults/    # OpenTelemetry, health checks (/health, /alive), resilience
  ProjectSetup.AppApi/
    Startups/Base/AppStartUp.cs    # pipeline: versioning, CORS, Swagger (api/app/* only), controllers, Serilog
    Startups/CommonAppStartUp.cs   # cross-cutting registrations + migrate-on-startup
    Startups/ModulesAppStartUp.cs  # one IAppStartup per module (IdentityAppStartUp)
  ProjectSetup.BackOfficeApi/      # same shape: BackOfficeStartUp / CommonBackOfficeStartUp / ModulesBackOfficeStartUp
  ProjectSetup.Shared/
    Modules/
      Common/                      # base entities, GuidRepo + factories, ApiResponse envelope,
                                   # exception middleware, validation filter, module loaders, migrations helpers
      Identity/
        Controllers/App/V1/        # api/app/identity/user/v1/...
        Controllers/BackOffice/V1/ # api/backoffice/identity/user/v1/...
        Data/DatabaseContext/      # IdentityAppDbContext, IdentityBackOfficeDbContext, fluent configurations
        Data/Factory/              # IdentityApp/BackOfficeGuidRepoFactory<T>
        Data/Migrations/           # Init_Identity, init.sql, design-time factory, MigrationCommand.txt
        Domain/{Models,Inputs,ViewModels}/
        Services/User/             # IUserService / UserService
```

Module startups are discovered by reflection (`IAppStartup` / `IBackOfficeStartup`, constructor `(IConfiguration)`),
so adding a module means adding its folder under `Shared/Modules/` and one startup class per API.

## Identity module

`User` (table `identity_users`, soft delete through `DeletedDate` + query filter): `Email` (unique among non-deleted), `Name`, `Disabled`, `LastLogin`.

| Method | Route |
|--------|-------|
| GET    | `api/backoffice/identity/user/v1/search?q=&page=1&pageSize=50` |
| GET    | `api/backoffice/identity/user/v1/get?id=` |
| POST   | `api/backoffice/identity/user/v1/create` |
| PUT    | `api/backoffice/identity/user/v1/update?id=` |
| DELETE | `api/backoffice/identity/user/v1/delete?id=` |
| GET    | `api/app/identity/user/v1/get?id=` |

No authentication is wired yet; add an auth filter on the controllers (and fill `HttpContext.Items["AuthenticatedUser"]`, read by `BaseControllerV1.ModelInToken`) when SSO is added.

## Run locally

With Aspire (needs Docker; Postgres credentials in `ProjectSetup.AppHost/appsettings.Development.json`):

```bash
dotnet run --project src/ProjectSetup.AppHost
```

Or against a standalone PostgreSQL. A sample one ships as Docker Compose (`src/docker-compose.yml`, Postgres 17 on port 5432,
database/user/password `projectsetup`, matching each API's `appsettings.Development.json`). On first start it applies the generated
Identity `init.sql` and seeds sample users (`src/docker/postgres/02-seed.sql`). Don't run it at the same time as the AppHost — both use port 5432.

```bash
cd src
docker compose up -d        # docker compose down -v to wipe and re-seed
```

Then run the APIs:

```bash
dotnet run --project src/ProjectSetup.AppApi          # http://localhost:5032 (Swagger at /), applies migrations in Development
dotnet run --project src/ProjectSetup.BackOfficeApi   # http://localhost:5033 (Swagger at /)
```

## Sample data

In Development the App API seeds sample data after applying migrations (`Database:SeedOnStartup` in
`ProjectSetup.AppApi/appsettings.Development.json`), whichever database it points at (Aspire, Docker Compose or your own).
Each module registers an `IDataSeeder` (Identity: `Modules/Identity/Data/Seeding/IdentitySeeder.cs`, ~40 users, some disabled
or soft-deleted). Seeders are idempotent — they only add rows whose email doesn't exist yet — so restarts add nothing.
To add sample data for a new module: implement `IDataSeeder` and register it in that module's `IAppStartup`.

## Migrations

One migrations folder and history table (`__ef_migrations_<module>`) per module. Commands are in
`src/ProjectSetup.Shared/Modules/Identity/Data/Migrations/MigrationCommand.txt` (run from `src/ProjectSetup.Shared`, requires `dotnet-ef`).

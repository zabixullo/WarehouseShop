# Progress Report — LinenDish Warehouse Management System

Course: ITPU Bachelor's Program, Semester 4 (2025–2026), .NET module
Subject area: Bed Linens and Dishes Warehouse (upgrade of the Semester 3 console app)

## Semester 4 plan

- [x] Solution restructured to the target 6-layer + 2-test-project architecture
- [x] Domain: `AppUser` + `UserRole` added alongside the existing `Product`
- [x] `WSS.DAL` (CSV file repository) removed; replaced by `WSS.Infrastructure` (EF Core)
- [x] EF Core Code First model + `InitialCreate` migration, with the old CSV sample data
      migrated into `HasData` seed rows
- [x] Full CRUD (`ADD`/`UPDATE`/`DELETE`) alongside the existing `LIST`/`SEARCH`
- [x] Role-based auth: anonymous read-only session by default, `LOGIN` elevates to Admin
- [x] PBKDF2 password hashing (BCL only, no external package)
- [x] Dependency injection throughout (`Microsoft.Extensions.DependencyInjection`)
- [x] Fully asynchronous I/O (EF Core async methods, `async`/`await` end-to-end, no
      `.Result`/`.Wait()`)
- [x] Configuration via `appsettings.json` + Options pattern (`AdminSeedOptions`,
      `ConnectionStrings`)
- [x] Unit tests (Moq + fakes) and integration tests (EF Core InMemory)
- [x] README rewritten for the new architecture, roles, and command set
- [ ] Final presentation prepared

## Progress Log

### 2026-08-16 (Semester 3 baseline)
- Scaffolded the solution as six layered projects, with strictly one-directional project
  references. `Product` validates all invariants in its constructor. `InventoryFileProductRepository`
  read a pipe-delimited CSV with malformed-row skipping. `ProductService` implemented combinable
  `SEARCH` filters and `LIST` sorting. `CommandController` dispatched `HELP`/`LIST`/`SEARCH`/`EXIT`.
  36/36 xUnit tests passing.

### 2026-08-16 (Semester 4 upgrade)
- Created `WarehouseSearchSystem.sln` and renamed `tests/WSS.Tests` → `tests/WSS.UnitTests`.
- Added `WSS.Infrastructure` (EF Core `WarehouseDbContext`, Fluent API configurations for
  `Product`/`AppUser`, `IProductRepository`/`IUserRepository` + implementations) and deleted
  `WSS.DAL` and `data/inventory.txt` entirely — the database is now the sole source of truth.
  Verified `Product`'s existing immutable, validating constructor needs **no changes** to work
  with EF Core: its parameter names already match its property names exactly, so EF Core 8's
  constructor-binding materializes it directly, and `DbContext.Entry(...).CurrentValues.SetValues(...)`
  updates it via backing fields despite the get-only properties. Confirmed this by generating and
  inspecting the actual migration rather than assuming it would work.
- Extended `WSS.Service`: async CRUD on `IProductService`, a `ProductFactory` (revives the
  "Factory" pattern — grep confirmed no such class actually existed in the Semester 3 code
  despite the brief mentioning it) that centralizes building a validated `Product` from raw
  create/update input, `AuthService`/`IAuthService`, a from-scratch `Pbkdf2PasswordHasher`
  (`System.Security.Cryptography.Rfc2898DeriveBytes`, 100k iterations, no external package), and
  `ISessionContext`/`SessionContext` holding the in-memory current-role state.
- Extended `WSS.Controller`: `ICommandHandler` gained `RequiresAdmin` and an async
  `ExecuteAsync`; `CommandController` became the single enforcement point for Admin-only
  commands (checks the session before invoking a handler) and filters `HELP` output by role.
  Added `LoginCommandHandler`, `AddCommandHandler`, `UpdateCommandHandler`,
  `DeleteCommandHandler`; factored shared key=value/enum/number parsing out of `SearchCommandHandler`
  into `CommandArgParsing`/`ProductArgParser` to avoid duplicating it across the new handlers.
- `WSS.App` rewritten around `Host.CreateApplicationBuilder`: DI registrations for the DbContext,
  both repositories, both services, the password hasher, session context, all command handlers,
  and the controller; `AdminSeedOptions` bound from `appsettings.json` via the Options pattern;
  `DbInitializer` applies pending migrations and seeds the configured admin account (hashed) on
  first run only. Had to explicitly anchor the host's content root to `AppContext.BaseDirectory`
  — the default (current working directory) meant `appsettings.json` wasn't found when running
  `dotnet run --project src/WSS.App` from the repo root instead of from inside the project folder.
- Generated the `InitialCreate` migration (`dotnet ef migrations add`, `dotnet-ef` installed as a
  global tool) and verified it end-to-end against a real SQL Server instance running in a local
  Docker container (LocalDB isn't available on Linux): migrations apply automatically on
  startup, the admin account is seeded and hashed correctly, and the full
  `LOGIN` → `ADD` → `LIST` → `UPDATE` → `SEARCH` → `DELETE` flow — plus a rejected write attempt
  from an unauthenticated session — all worked against persisted data, not just in tests.
- **Database provider changed twice after the initial SQL Server pass**, both times at explicit
  request: first to PostgreSQL (`Npgsql.EntityFrameworkCore.PostgreSQL`), then to SQLite
  (`Microsoft.EntityFrameworkCore.Sqlite`) as the final choice, to drop the Docker/external-server
  dependency entirely — the whole project now runs from just the .NET SDK. Each swap meant: swap
  the EF Core provider package, change one `options.UseXxx(...)` call, delete and regenerate the
  `InitialCreate` migration (migrations are provider-specific — column types like
  `decimal(10,2)`/`numeric(10,2)`/`TEXT` differ per provider), and re-verify end-to-end. Also
  replaced the SQL-Server-specific `HasColumnType("decimal(10,2)")` on `Product.Price` with the
  provider-agnostic `HasPrecision(10, 2)` so it translates correctly for whichever provider is
  active. Removed the now-stale Docker container.
- Hit a second content-root-style gotcha specific to SQLite: a relative `Data Source=...` path in
  the connection string resolves against the **process's working directory**, not the host's
  content root — so depending on where `dotnet run` was invoked from, the `.db` file could land
  in the repo root instead of next to the app. Fixed by parsing the connection string with
  `SqliteConnectionStringBuilder` and rewriting a relative `DataSource` to an absolute path under
  `AppContext.BaseDirectory` before registering the `DbContext`. Verified the fix by running from
  both the repo root and the project folder and confirming the `.db` file always lands in
  `src/WSS.App/bin/Debug/net8.0/`, then inspected it directly (Python's stdlib `sqlite3` module,
  since the `sqlite3` CLI wasn't installed in the dev sandbox) to confirm the seeded admin row and
  28 seeded products are actually there, not just visible through the app.
- Added `WSS.IntegrationTests` (EF Core InMemory provider, so `dotnet test` needs no database at
  all) covering the same flows so CI/grading doesn't depend on a live database. Extended
  `WSS.UnitTests` with Moq (`AuthServiceTests`, authorization-rejection cases in
  `CommandControllerTests`) alongside the existing hand-rolled `FakeProductRepository`, plus new
  `AppUserTests` and `ProductFactoryTests`.
- Verified: `dotnet build WarehouseSearchSystem.sln` succeeds with 0 warnings/errors;
  `dotnet test WarehouseSearchSystem.sln` passes 59/59 (55 unit + 4 integration), against both
  the SQL Server and final SQLite configurations.
- Added a `CommandParserTests.cs` regression suite (6 cases) after finding that
  `CommandParser` split on raw whitespace with no awareness of quotes — a value like
  `name="Egyptian Cotton Duvet"` was silently torn into three separate arguments instead of one.
  Fixed by rewriting `CommandParser.Tokenize` as a small character-scanning state machine that
  treats a double-quoted span as one token (quotes stripped, internal spaces kept), rather than
  a single `Split(' ')` call.
- Removed `WarehouseSearchSystem.sln` at the user's request — every `dotnet build`/`run`/`test`
  command in the README now targets the relevant `.csproj` directly instead. Verified all of
  them still work project-by-project with no solution file present. (61/61 unit +
  4/4 integration tests still pass; 65/65 total.)

## Reflection

- **Biggest architectural question this semester:** where repository *interfaces* should live.
  The brief's own dependency-direction text puts them in `Infrastructure` alongside their EF
  Core implementations (`Service (interfaces) → Infrastructure (repository interfaces,
  implemented in Infrastructure)`), which is what Semester 3's `WSS.DAL` already did — so this
  semester kept that shape rather than moving interfaces into `Service`/`Domain` for a more
  textbook-strict Clean Architecture, since the assignment is explicit about it.
- **Where the Semester 3 layering paid off:** almost none of `WSS.View` needed to change (one
  method signature grew a role-label parameter), and `SearchCommandHandler`'s filter-parsing
  logic was reusable nearly as-is for `ADD`/`UPDATE` once factored into a shared parser — the
  original one-directional dependency chain meant the upgrade was additive in most layers rather
  than a rewrite.
- **What I'd do differently with more time:** a masked interactive password prompt for `LOGIN`
  instead of a plain command argument (documented as a known simplification in the README), and
  moving `ProductSortField`/pagination into the repository as an `IQueryable` pipeline instead of
  loading the full catalog into memory on every `GetAllAsync` call — fine at 28-ish rows, not at
  scale.

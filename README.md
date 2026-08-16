# LinenDish Warehouse Management System

A C# console app for managing a warehouse inventory of bed linens and dishes: layered
architecture, EF Core Code First + Migrations (SQLite), role-based auth, DI, and async I/O
throughout.

- **Version:** 2.0.0 · **Developer:** `Zabikhullohkhuja_Rastamkhujaev`

## Run it

Requires only the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — no database
server to install. The SQLite file (`warehouseshop.db`) is created automatically, migrations
apply on startup, and the catalog (28 sample products) plus a default admin account are seeded
on first run.

```bash
dotnet build src/WSS.App/WSS.App.csproj
dotnet run --project src/WSS.App
dotnet test tests/WSS.UnitTests/WSS.UnitTests.csproj
dotnet test tests/WSS.IntegrationTests/WSS.IntegrationTests.csproj
```

Default admin login: **`admin` / `Admin123!`** (from `AdminSeed` in `src/WSS.App/appsettings.json`
— change before using anywhere but a local dev database).

## Project layout

```
WSS.Domain          Product, AppUser, enums, domain exceptions — no dependencies.
WSS.Infrastructure  EF Core: DbContext, entity configs + seed data, Migrations, repositories.
WSS.Service         CRUD, search/sort, ProductFactory, auth, password hashing, session state.
WSS.Controller      Command parsing/dispatch, Admin-only authorization gate.
WSS.View            Console I/O.
WSS.App             Composition root: DI, config (Options pattern), migrate + seed, REPL loop.
tests/WSS.UnitTests         xUnit + Moq — Domain/Service/Controller, no real database.
tests/WSS.IntegrationTests  Controller → Service → Repository → EF Core InMemory.
```

Dependency direction: `View → Controller → Service → Infrastructure → Domain`. Everything is
registered in and resolved from `Microsoft.Extensions.DependencyInjection` — no manual `new` of
dependencies in business logic.

## Roles & commands

Sessions start as anonymous, read-only **User**; `LOGIN` elevates to **Admin** for writes.

| Command | Role | Description |
|---|---|---|
| `HELP` | any | Commands available for your current role. |
| `LOGIN <user> <pass>` | any | Authenticate, elevating to Admin on success. |
| `LIST [sortBy] [asc\|desc]` | any | Browse the catalog. |
| `SEARCH key=value ...` | any | Combinable filters: `id`, `name`, `category`, `subcategory`, `minPrice`, `maxPrice`, `minQty`, `maxQty`, `inStock`. |
| `ADD key=value ...` | **Admin** | `name`, `category`, `subcategory`, `price`, `quantity` required; `material`/`color`/`supplier` optional. |
| `UPDATE <id> key=value ...` | **Admin** | Partial update — only given fields change. |
| `DELETE <id>` | **Admin** | Remove a product. |
| `EXIT` | any | Quit. |

```
LOGIN admin Admin123!
ADD name="Egyptian Cotton Duvet" category=BedLinens subcategory=DuvetCover price=79.99 quantity=6
UPDATE 29 price=69.99 quantity=10
DELETE 29
```

Admin-only commands from a `User` session are rejected up front with "Access denied" — the
database is never touched.

## Design patterns

- **Command** — `ICommandHandler` + `CommandController` dispatch; also the single place that
  enforces Admin-only authorization.
- **Factory** — `ProductFactory` builds a validated `Product` from raw create/update input,
  shared by `CreateAsync`/`UpdateAsync`.
- **DI** replaces a manual service/repository factory — `Program.cs` is the one place deciding
  which concrete type backs each interface.

## Testing

```bash
dotnet test tests/WSS.UnitTests/WSS.UnitTests.csproj
dotnet test tests/WSS.IntegrationTests/WSS.IntegrationTests.csproj
```

`WSS.UnitTests` mocks/fakes repositories (no database); `WSS.IntegrationTests` runs the real
stack against EF Core's InMemory provider. The full flow was also verified manually against a
real SQLite database (`report.md` has the log).

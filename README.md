# LinenDish Warehouse Search System

A C# console app for searching and browsing a warehouse inventory of bed
linens and dishes, built with a layered architecture (low coupling, high
cohesion, SOLID).

- **Version:** 1.0.0
- **Developer:** `Zabikhullohkhuja_Rastamkhujaev` `<Zabikhullohkhuja_Rastamkhujaev@student.itpu.uz>`

## Build & run

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet build
dotnet run --project src/WSS.App
dotnet test
```

`data/inventory.txt` is located automatically relative to the repo root. To
use a different file: `dotnet run --project src/WSS.App -- path/to/file.txt`

## Solution layout

```
src/
  WSS.Domain      Product entity, enums, domain exceptions. No dependencies.
  WSS.DAL         Reads/parses the inventory file. IProductRepository + implementation.
  WSS.Service     Search/filter/sort logic. IProductService + implementation.
  WSS.Controller  Parses commands, calls Service, returns CommandResult (no Console I/O).
  WSS.View        All Console I/O. IView + ConsoleView.
  WSS.App         Composition root (Program.cs) + AppRunner (the REPL loop).
tests/
  WSS.Tests       xUnit tests for Domain, DAL, Service, and Controller.
data/
  inventory.txt   Sample data.
```

**Low coupling:** each layer depends only on the interface below it —
`Service` depends on `IProductRepository`, `Controller` depends on
`IProductService` and `ICommandHandler`, `View` depends only on `Domain`.
`Controller` and `View` never reference each other; they're wired together
only in `WSS.App.AppRunner`. All project references are one-directional
(`Domain ← DAL ← Service ← Controller`, `Domain ← View`), so there are no
circular dependencies.

## Data file format

Pipe-delimited text, one product per line:

```
Id|Name|Category|SubCategory|Material|Price|Quantity|Color|Supplier
```

| Field | Notes |
|---|---|
| Id | positive integer, unique |
| Name | must not be empty |
| Category | `BedLinens` \| `Dishes` |
| SubCategory | BedLinens: `Sheets`, `Pillowcase`, `DuvetCover`, `Blanket` — Dishes: `Plate`, `Bowl`, `Cup`, `Cutlery`, `Cookware` |
| Material | e.g. Cotton, Linen, Ceramic, Porcelain |
| Price | decimal, non-negative |
| Quantity | non-negative integer |
| Color / Supplier | free text |

Blank lines and lines starting with `#` are ignored. Any other malformed line
is skipped with a warning at startup instead of crashing the app.

## Command syntax

| Command | Description |
|---|---|
| `HELP` | List available commands. |
| `LIST [sortBy] [asc\|desc]` | `sortBy` ∈ `id`, `name`, `category`, `subcategory`, `price`, `quantity` (default `id asc`). |
| `SEARCH key=value [key=value ...]` | One or more combinable filters (AND logic). A bare word is shorthand for `name=`. |
| `EXIT` | Quit. |

`SEARCH` keys: `id`, `name`, `category`, `subcategory`, `minPrice`,
`maxPrice`, `minQty`, `maxQty`, `inStock`.

```
LIST price desc
SEARCH Cotton
SEARCH category=dishes minPrice=5 maxPrice=20 inStock=true
```

Invalid commands or filter values print a friendly error and return to the
prompt instead of crashing.

## Testing

`WSS.Tests` (xUnit) covers:

- **Domain** — `Product` constructor validation.
- **DAL** — file parsing, malformed-line handling, file-not-found.
- **Service** — search filter combinations and sorting.
- **Controller** — command dispatch and error handling.

```bash
dotnet test
```

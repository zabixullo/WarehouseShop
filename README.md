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

## Tree of project 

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
## Testing

`WSS.Tests` (xUnit) covers:

- **Domain** — `Product` constructor validation.
- **DAL** — file parsing, malformed-line handling, file-not-found.
- **Service** — search filter combinations and sorting.
- **Controller** — command dispatch and error handling.

```bash
dotnet test
```

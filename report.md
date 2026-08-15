# Progress Report — LinenDish Warehouse Search System

Course: ITPU Bachelor's Program, Semester 3 (2025–2026), C# module
Subject area: Bed Linens and Dishes Warehouse

## Plan

- [x] Domain model finalized
- [x] DAL: file parsing + malformed-row handling
- [x] Service: search/filter/sort logic
- [x] Controller: command parsing + dispatch
- [x] View: console I/O
- [x] App: composition root + REPL loop
- [x] Unit tests (Domain, DAL, Service, Controller)
- [x] README finalized
- [ ] Final presentation prepared

## Progress Log

### 2026-08-16
- Scaffolded the solution as six layered projects (`WSS.Domain`, `WSS.DAL`,
  `WSS.Service`, `WSS.Controller`, `WSS.View`, `WSS.App`) plus `WSS.Tests`,
  with strictly one-directional project references and no circular
  dependencies.
- `Product` is an immutable domain entity that validates all invariants
  (positive Id, non-empty Name, category/sub-category compatibility,
  non-negative Price/Quantity) in its constructor, throwing
  `DomainValidationException` on violation.
- `InventoryFileProductRepository` reads the pipe-delimited `data/inventory.txt`,
  skips blank lines and `#` comments, and collects a warning (rather than
  crashing) for any malformed row via `ProductLineParser`.
- `ProductService` implements combinable `SEARCH` filters (id, name,
  category, subcategory, price/qty range, inStock) and `LIST` sorting by
  six fields in either direction.
- `CommandController` parses `HELP` / `LIST` / `SEARCH` / `EXIT` and
  dispatches to per-command handlers, returning a `CommandResult` with no
  direct Console I/O — all console interaction lives in `ConsoleView`.
- `AppRunner` (in `WSS.App`) is the composition root: wires the repository,
  service, controller, and view together and runs the REPL loop.
- Sample data file (`data/inventory.txt`) populated with bed linen and
  dishware products across all sub-categories.
- Wrote `WSS.Tests` (xUnit) covering Domain construction/validation, DAL
  parsing and malformed-row/file-not-found handling, Service search/sort
  logic (against a `FakeProductRepository`), and Controller dispatch.
- Verified: `dotnet build src/WSS.App/WSS.App.csproj` succeeds with 0
  warnings/errors; `dotnet test tests/WSS.Tests/WSS.Tests.csproj` passes
  36/36.
- Wrote README covering build/run instructions, solution layout, the
  low-coupling argument, data file format, and command syntax.

## Reflection

- **Hardest part of the layer dependency rule:** keeping `Controller` and
  `View` from referencing each other. Both need the "current state" of a
  command (what was typed, what came back), so the natural shortcut is to
  let one call the other directly. Instead, `Controller` returns a
  `CommandResult` value and knows nothing about Console; `View` only reads
  that result. The two are wired together in `WSS.App.AppRunner`, which is
  allowed to know about both. This kept the one-directional reference chain
  (`Domain ← DAL ← Service ← Controller`, `Domain ← View`) intact.
- **What I'd do differently with more time:** make `ProductLineParser`
  report which specific field failed (e.g. "Price" vs "SubCategory") instead
  of just the line number, and add a `WSS.Tests` project for `View`
  rendering by injecting a fake `TextWriter`, which was skipped since `View`
  is pure I/O.
- **Most visible SOLID principle:** Open/Closed, in `ICommandHandler`.
  `CommandController` dispatches by looking up a handler's `Name` in a
  collection — adding a new command (e.g. `STATS`) means writing one new
  class that implements `ICommandHandler` and registering it in `AppRunner`,
  with no changes to `CommandController` itself. Single Responsibility is
  the other clear one: each layer has exactly one reason to change (parsing
  format, filter logic, command syntax, or console rendering), which is
  also why the six-layer split made the malformed-row handling in the DAL
  easy to isolate and test without touching Service or Controller.

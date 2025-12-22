# Lab2 — Cinema (.NET)

## Projects
- **Cinema.Common** — класи домену + `ICrudServiceAsync<T>` та `CrudServiceAsync<T>` (async CRUD, IEnumerable, пагінація, Save/Load).
- **Cinema.Console** — консольний застосунок-демо (Parallel/async, LINQ min/max/avg, події, синхронізація).
- **Cinema.Tests** — unit-тести для `CrudServiceAsync<T>` (xUnit).

## Run (CLI)
```bash
dotnet build
dotnet run --project Cinema.Console
dotnet test
```

## Output files
Після запуску консолі JSON з даними зберігаються у:
`Cinema.Console/bin/Debug/net9.0/data/`

# GameStoreApi — Learning Documentation

Study notes for recalling concepts and navigating the codebase.  
Written for **learning**: go back and forth via the hierarchy below. Expand this tree as you progress.

---

## How to use these docs

1. Start at **[01-overview](01-overview/README.md)** for the big picture.
2. Drill into a layer when you need detail (API → domain → data → hosting).
3. Check **[99-progress](99-progress/README.md)** for “what works today” vs “what’s next”.
4. When you learn something new, add a file under the right folder and link it from that folder’s `README.md`.

---

## Table of contents

| # | Section | What you’ll recall |
|---|---------|-------------------|
| 01 | [Overview](01-overview/README.md) | Architecture, request flow, project layout |
| 02 | [API layer](02-api-layer/README.md) | Minimal APIs, routes, DTOs, validation |
| 03 | [Domain layer](03-domain-layer/README.md) | Entities (`Game`, `Genre`), annotations |
| 04 | [Data layer](04-data-layer/README.md) | DbContext, migrations, `MigrateDb` |
| 05 | [Hosting](05-hosting/README.md) | `Program.cs`, DI, configuration |
| 99 | [Progress](99-progress/README.md) | Current state, gaps, next learning steps |

---

## Quick mental model

```
HTTP request
    → Minimal API endpoints (GamesEndpoints)
        → DTOs (Create / Update / GameDto)
            → [today] in-memory List<GameDto>
            → [next]  DbContext → PostgreSQL
```

Persistence (EF Core + migrations) is already scaffolded; endpoints still use an in-memory list. See [current state](99-progress/current-state.md).

---

## File map (source ↔ docs)

| Source | Docs |
|--------|------|
| `Program.cs` | [05-hosting/program.md](05-hosting/program.md) |
| `Endpoints/GamesEndpoints.cs` | [02-api-layer/endpoints.md](02-api-layer/endpoints.md) |
| `Dtos/*` | [02-api-layer/dtos.md](02-api-layer/dtos.md) |
| `Models/*` | [03-domain-layer/models.md](03-domain-layer/models.md) |
| `Data/GameStoreContext.cs` | [04-data-layer/dbcontext.md](04-data-layer/dbcontext.md) |
| `Data/DataExtensions.cs` | [04-data-layer/data-extensions.md](04-data-layer/data-extensions.md) |
| `Migrations/*` | [04-data-layer/migrations.md](04-data-layer/migrations.md) |
| `appsettings*.json` | [05-hosting/configuration.md](05-hosting/configuration.md) |

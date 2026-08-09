# 01 — Overview

Big-picture orientation before diving into layers.

## Contentsw

| Doc | Purpose |
|-----|---------|
| [architecture.md](architecture.md) | Layers, request flow, ASP.NET Minimal API shape |
| [project-structure.md](project-structure.md) | Folders, files, packages |

## Recall in 30 seconds

- This is an **ASP.NET Core Minimal API** (`.NET 10`) for a game store.
- **API surface:** CRUD under `/games`.
- **Today:** endpoints store games in a static `List<GameDto>` (in memory).
- **Also present:** EF Core + PostgreSQL models, context, migrations, and a `MigrateDb` startup helper — ready for persistence, not fully wired into endpoints yet.

← [Docs home](../README.md) · Next → [Architecture](architecture.md)

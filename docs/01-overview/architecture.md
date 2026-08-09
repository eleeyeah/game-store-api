# Architecture

## 1. Style of application

| Concept | In this project |
|---------|-----------------|
| Host | ASP.NET Core web app (`Microsoft.NET.Sdk.Web`) |
| API style | **Minimal APIs** (no Controllers folder) |
| Endpoints | Grouped in static extension methods (`MapGamesEndpoints`) |
| Data access (target) | EF Core + Npgsql → PostgreSQL |
| Data access (current endpoints) | In-memory `List<GameDto>` |

## 2. Logical layers (learning lens)

Think in layers even if folders are small — this matches Clean Architecture / DDD habits later.

```
┌─────────────────────────────────────────┐
│  Hosting / Composition root             │
│  Program.cs, appsettings, DI            │
├─────────────────────────────────────────┤
│  API (transport)                        │
│  Endpoints + DTOs + validation          │
├─────────────────────────────────────────┤
│  Domain                                 │
│  Game, Genre entities                   │
├─────────────────────────────────────────┤
│  Data / Infrastructure                  │
│  DbContext, migrations, MigrateDb       │
│  PostgreSQL                             │
└─────────────────────────────────────────┘
```

**SOLID hint:** endpoints should depend on abstractions for persistence later (e.g. a repository or DbContext injection), not a static list — that’s the natural next refactor.

## 3. Request flow (today)

```
Client
  → HTTP (e.g. GET /games/1)
    → MapGroup("/games") route
      → lambda / handler in GamesEndpoints
        → List<GameDto> lookup
          → Results.Ok / NotFound / CreatedAtRoute / NoContent
```

## 4. Request flow (intended with EF)

```
Client
  → endpoint handler
    → inject GameStoreContext (scoped)
      → query/update DbSet<Game>
        → SaveChangesAsync
          → PostgreSQL
```

`MigrateDb` runs **once at startup** (before traffic), not per request — see [data-extensions](../04-data-layer/data-extensions.md).

## 5. Cross-cutting pieces already in play

| Concern | Mechanism |
|---------|-----------|
| Validation | Data annotations on DTOs + `builder.Services.AddValidation()` |
| Configuration | Connection string from `appsettings` / secrets |
| Schema evolution | EF migrations |

## 6. Concepts to keep straight

| Term | Meaning |
|------|---------|
| DTO | Shape crossing the HTTP boundary |
| Entity / Model | Shape persisted / tracked by EF |
| DbContext | EF session + change tracker |
| Migration | Versioned schema change |
| Extension method | `this WebApplication app` helpers (`MapGamesEndpoints`, `MigrateDb`) |

← [Section](README.md) · Next → [Project structure](project-structure.md)

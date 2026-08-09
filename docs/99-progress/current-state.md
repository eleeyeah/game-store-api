# Current state (snapshot)

Last reviewed against the codebase when this docs tree was created.

## 1. What works end-to-end today

| Area | Status |
|------|--------|
| Minimal API `/games` CRUD | ✅ In-memory `List<GameDto>` |
| Seeded sample games | ✅ Static list in `GamesEndpoints` |
| Create/Update DTO annotations | ✅ On DTOs |
| `AddValidation()` | ✅ Registered |
| EF models `Game` / `Genre` | ✅ Present |
| `GameStoreContext` + `AddNpgsql` | ✅ Registered |
| Migrations (`InitialCreate`, string lengths) | ✅ Present in project |
| PostgreSQL connection string config | ✅ `ConnectionStrings:GameStore` |

## 2. Gaps / not wired yet

| Gap | Detail |
|-----|--------|
| Endpoints ↔ EF | Handlers do **not** use `GameStoreContext` |
| `MigrateDb` | Implemented but **not called** from `Program.cs` |
| `UpdateGameDto` | Exists but PUT still uses `CreateGameDto` |
| Genre as relation | API uses genre **name string**; DB model uses **GenreId** |
| Id generation | `Games.Count + 1` vs DB identity |
| DELETE semantics | Always `204`, even if id missing |
| Price rules | DTO `1..999.99` vs entity `0..1000` |

## 3. Dual-track mental model

```
┌──────────────────────┐     ┌──────────────────────────┐
│  API track (live)    │     │  Data track (scaffolded) │
│  DTOs + List store   │     │  Models + Context + EF   │
│  /games endpoints    │ ──✗ │  Migrations + MigrateDb │
└──────────────────────┘     └──────────────────────────┘
         Not connected yet — connecting them is the next big step
```

## 4. Self-check

After reading the docs, you should be able to explain:

1. How a GET `/games/{id}` is handled today.
2. How a migration is created and applied.
3. Why `MigrateDb` needs a DI scope.
4. Why `GameDto.Genre` is not the same as `Game.GenreId`.

← [Section](README.md) · Next → [Next steps](next-steps.md)

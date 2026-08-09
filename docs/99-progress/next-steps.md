# Next steps (learning roadmap)

Suggested order — implement in code when ready, then **add/update docs** under the matching section.

## 1. Near-term (connect the tracks)

| Step | Why | Doc to update/add |
|------|-----|-------------------|
| Call `app.MigrateDb()` after `Build()` | Schema applies on startup | `04-data-layer/data-extensions.md`, `05-hosting/program.md` |
| Inject `GameStoreContext` into endpoints | Replace in-memory list | `02-api-layer/endpoints.md` |
| Map DTO ↔ entity (incl. genre) | Align string genre vs `GenreId` | new `02-api-layer/mapping.md` |
| Use `UpdateGameDto` on PUT | Consistent write models | `02-api-layer/dtos.md` |
| Seed genres/games via EF | Replace static list seed | new `04-data-layer/seeding.md` |

## 2. Mid-term (design quality)

| Step | Concepts | Possible docs |
|------|----------|---------------|
| Async EF APIs (`ToListAsync`, etc.) | Scalability | endpoints / data |
| `Include` / projections | Loading strategies | new data doc |
| Repository or query services | DIP, testability | new `06-application/` |
| Align validation ranges | Consistency | validation.md |
| Proper 404 on DELETE | HTTP semantics | endpoints.md |

## 3. Later (SDLC / production habits)

| Step | Concepts | Possible docs |
|------|----------|---------------|
| Integration tests | TDD | new `07-testing/` |
| CI migrate job | Controlled deploys | hosting / devops |
| AuthN/AuthZ | Security | new `08-security/` |
| Problem details / error handling | API consistency | api-layer |

## 4. Doc stubs to create when you get there

Copy this checklist into PRs or notes; create files when content exists:

```
docs/
  02-api-layer/mapping.md          # DTO ↔ entity
  04-data-layer/seeding.md         # HasData / startup seed
  06-application/README.md         # use cases / services
  07-testing/README.md
  08-security/README.md
```

Update [docs/README.md](../README.md) TOC when adding a new top-level section (`06+`).

## 5. Review loop

After each learning chunk:

1. Re-read the layer README (30-second recall).
2. Answer that section’s flashcards aloud.
3. Adjust [current-state.md](current-state.md) so docs never lie about the code.

← [Current state](current-state.md) · Up → [Section](README.md)

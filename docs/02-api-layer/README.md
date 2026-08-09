# 02 — API layer

HTTP surface: routes, handlers, DTOs, validation.

## Contents

| Doc | Purpose |
|-----|---------|
| [endpoints.md](endpoints.md) | `/games` CRUD, route groups, results |
| [dtos.md](dtos.md) | `GameDto`, `CreateGameDto`, `UpdateGameDto` |
| [validation.md](validation.md) | Annotations + `AddValidation()` |

## Recall in 30 seconds

- All game routes live under **`/games`** via `MapGroup`.
- Handlers currently mutate a **static in-memory list**.
- Input uses **records** with data annotations; output is `GameDto`.
- `UpdateGameDto` exists but PUT still binds **`CreateGameDto`** (gap to fix later).

← [Docs home](../README.md) · Next → [Endpoints](endpoints.md)

# 03 — Domain layer

Entities that represent the game store in the database model.

## Contents

| Doc | Purpose |
|-----|---------|
| [models.md](models.md) | `Game`, `Genre`, relationships, annotations |

## Recall in 30 seconds

- Domain here is thin: two entities with FK relationship.
- `Game` belongs to a `Genre` via `GenreId`.
- These models feed **EF migrations**; endpoints still use DTOs/in-memory list.

← [Docs home](../README.md) · Next → [Models](models.md)

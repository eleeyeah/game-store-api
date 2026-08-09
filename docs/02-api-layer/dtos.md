# DTOs

Source: `Dtos/`

## 1. What a DTO is

**Data Transfer Object** — a contract for data crossing a boundary (here: HTTP JSON ↔ API).

| Prefer DTOs for | Prefer entities for |
|-----------------|---------------------|
| Request/response shapes | Persistence / relationships |
| Hiding internal fields | EF change tracking |
| Per-operation validation | Table mapping |

## 2. Catalog

### 2.1 `GameDto` (response / read model)

```csharp
public record GameDto(
    int Id,
    string Name,
    string Genre,      // string label — not GenreId
    decimal Price,
    DateOnly ReleaseDate
);
```

- **Immutable record** — positional properties.
- Used as the in-memory store element and API response shape.
- `Genre` as `string` differs from entity model (`GenreId` + navigation) — important when wiring EF.

### 2.2 `CreateGameDto` (write model — create)

| Property | Annotations |
|----------|-------------|
| `Name` | `[Required]`, `[StringLength(50)]` |
| `Genre` | `[Required]`, `[StringLength(20)]` |
| `Price` | `[Range(1, 999.99)]` |
| `ReleaseDate` | (none) |

No `Id` — server assigns it.

### 2.3 `UpdateGameDto` (write model — update)

Same shape/annotations as `CreateGameDto` today.

**Gap:** defined but **not used** by `PUT` (handler still takes `CreateGameDto`). Using a separate type is good practice even when fields match — create vs update can diverge later (e.g. partial updates).

## 3. Records vs classes (recall)

| Records here | Why it fits |
|--------------|-------------|
| Value-like data | Equality by value |
| Concise positional syntax | Ideal for DTOs |
| `with` expressions | Handy for copies later |

## 4. DTO vs entity mismatch (critical)

| DTO (`GameDto`) | Entity (`Game`) |
|-----------------|-----------------|
| `Genre: string` | `GenreId: int` + `Genre?` nav |
| Flat for JSON | Relational for DB |
| No MaxLength on response DTO | `[MaxLength]` on entity columns |

When you connect endpoints to EF, you’ll **map** between these (manual mapping, extension methods, or a mapper library).

## 5. Flashcards

1. Why not return `Game` entities directly from the API?
2. Why separate Create and Update DTOs?
3. How does DTO `Genre` string relate to `Genres` table?

← [Endpoints](endpoints.md) · Next → [Validation](validation.md)

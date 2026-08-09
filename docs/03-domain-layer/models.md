# Domain models

Sources: `Models/Game.cs`, `Models/Genre.cs`

## 1. `Genre`

| Property | Notes |
|----------|--------|
| `Id` | PK (convention) |
| `Name` | `required`, `[MaxLength(20)]` → `varchar(20)` after migration |

Independent aggregate-ish lookup table (genres exist on their own).

## 2. `Game`

| Property | Notes |
|----------|--------|
| `Id` | PK |
| `Name` | `required`, `[MaxLength(50)]` |
| `Genre?` | **Navigation** property (optional in CLR; join data) |
| `GenreId` | **Foreign key** column (required) |
| `Price` | `decimal`, `[Range(0, 1000)]` |
| `ReleaseDate` | `DateOnly` → PostgreSQL `date` |
| Setters | `init` — set at construction; immutable after |

## 3. Relationship concepts

```
Genre (1) ──────── (many) Game
  Id  ◄────────────  GenreId
  Name               Genre (navigation)
```

| Term | In this code |
|------|----------------|
| Principal | `Genre` |
| Dependent | `Game` |
| FK | `Game.GenreId` |
| Navigation | `Game.Genre` |
| Delete behavior (InitialCreate) | Cascade (`ReferentialAction.Cascade`) |

You need **both** FK and navigation for a clear EF relationship; FK is what the database stores.

## 4. `required` + `init` (C# recall)

| Feature | Effect |
|---------|--------|
| `required` | Must be set during object initialization |
| `init` | Can set on create/`with`, not freely mutate later |
| `Genre?` | Navigation may be null if not `Include`d |

## 5. Domain vs API Genre representation

| Layer | Genre representation |
|-------|----------------------|
| Entity | `GenreId` + optional `Genre` object |
| DTO | `string Genre` (name only, denormalized for clients) |

Mapping later: resolve name → id on write; project id/name → string on read.

## 6. DDD / Clean Architecture note (forward-looking)

Today models live under `Models/` and are also EF entities (pragmatic for learning).

As the app grows you may:

- Keep entities persistence-aware (current approach), or
- Separate pure domain from EF configuration (`IEntityTypeConfiguration`).

No need to over-split yet — just know the seam exists.

## 7. Flashcards

1. Why keep `GenreId` if you already have `Genre`?
2. What does cascade delete mean for games when a genre is deleted?
3. How does `[MaxLength(50)]` show up in SQL after migrate?

← [Section](README.md) · Up → [Docs home](../README.md)

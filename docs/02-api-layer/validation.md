# Validation

## 1. Two places annotations appear

| Place | Example | Primary effect |
|-------|---------|----------------|
| DTOs | `[Required]`, `[StringLength]`, `[Range]` | **Request** validation (API) |
| Entities | `[MaxLength]`, `[Range]` | **Schema** (EF) + possible validation if validated |

Don’t confuse them: DTO rules protect the API; entity `[MaxLength]` drives column lengths in migrations.

## 2. Enabling validation

In `Program.cs`:

```csharp
builder.Services.AddValidation();
```

With this, invalid request bodies bound to annotated DTOs should fail with **400 Bad Request** before your handler logic runs (Minimal API validation integration).

## 3. Annotation cheat sheet (as used here)

| Attribute | Meaning |
|-----------|---------|
| `[Required]` | Must be present / non-null (per rules) |
| `[StringLength(50)]` | Max (and optional min) string length |
| `[Range(1, 999.99)]` | Numeric inclusive range on `CreateGameDto.Price` |
| `[MaxLength(50)]` | On entities — EF column max length |
| `[Range(0, 1000)]` | On `Game.Price` entity — note **different** range than DTO |

**Learning note:** DTO price range `1..999.99` vs entity `0..1000` are slightly out of sync — align them when you harden the design.

## 4. What validation does *not* do alone

- Does not create DB constraints beyond what EF maps (e.g. `[Range]` ≠ automatic CHECK unless configured).
- Does not replace authorization, business rules, or referential integrity (FK to existing genre).

## 5. Flashcards

1. Where do you put rules for HTTP input vs DB column length?
2. What status code do you expect for invalid POST body?
3. Why can DTO and entity ranges differ by mistake?

← [DTOs](dtos.md) · Up → [Section](README.md)

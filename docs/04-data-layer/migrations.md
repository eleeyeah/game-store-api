# Migrations

Sources: `Migrations/`

## 1. What migrations are

Versioned C# classes that change the database schema to match your EF model.

```
Edit models / configuration
        ↓
dotnet ef migrations add <Name>
        ↓
Review Up() / Down()
        ↓
dotnet ef database update
   or   Database.Migrate()
        ↓
PostgreSQL schema + __EFMigrationsHistory row
```

## 2. Generated artifacts

| File | Role |
|------|------|
| `YYYYMMDDHHMMSS_Name.cs` | `Up` / `Down` operations |
| `…Designer.cs` | Migration metadata |
| `GameStoreContextModelSnapshot.cs` | Full current model snapshot for the **next** diff |

Never hand-edit the snapshot casually — regenerate via EF tools when possible.

## 3. History in this project

### 3.1 `InitialCreate`

- Creates `Genres` (`Id`, `Name` as `text`).
- Creates `Games` (`Id`, `Name` as `text`, `GenreId`, `Price`, `ReleaseDate`).
- PK, FK `FK_Games_Genres_GenreId`, index `IX_Games_GenreId`.
- Cascade delete on genre → games.

### 3.2 `AddStringLengthConstraints`

- `Games.Name`: `text` → `character varying(50)`.
- `Genres.Name`: `text` → `character varying(20)`.
- Driven by `[MaxLength]` on entities.

## 4. CLI cheat sheet

Run from the project directory (`GameStoreApi/GameStoreApi`):

```bash
dotnet ef migrations add <DescriptiveName>
dotnet ef database update
dotnet ef migrations list
dotnet ef migrations remove          # last migration, if safe
dotnet ef database update <Name>     # target a specific migration
```

Requires design-time package (`Microsoft.EntityFrameworkCore.Design`) — already referenced.

## 5. `__EFMigrationsHistory`

Table EF uses to know which migrations are applied.  
`Database.Migrate()` applies only those **not** listed there.

## 6. `Migrate()` vs `EnsureCreated()`

| API | Use |
|-----|-----|
| `Migrate()` | Migration-based apps (this project) |
| `EnsureCreated()` | Prototypes only — **no** migration history; conflicts with migrations workflow |

## 7. Flashcards

1. What is the snapshot for?
2. What does `Up` vs `Down` mean?
3. How does EF know a migration is pending?

← [DbContext](dbcontext.md) · Next → [DataExtensions](data-extensions.md)

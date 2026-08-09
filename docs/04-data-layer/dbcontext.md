# DbContext (`GameStoreContext`)

Source: `Data/GameStoreContext.cs`

## 1. Role

`DbContext` is your EF Core **unit of work + identity map**:

- Talks to the database through a provider (Npgsql).
- Tracks entity instances and their states (`Added`, `Modified`, `Deleted`, `Unchanged`).
- Translates LINQ to SQL.

## 2. Declaration

```csharp
public class GameStoreContext(DbContextOptions<GameStoreContext> options)
    : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
}
```

| Piece | Meaning |
|-------|---------|
| Primary constructor + options | DI supplies connection/provider config |
| `DbSet<Game>` | Table-oriented API for queries/updates |
| `Set<Game>()` | Returns the set for that entity type |

## 3. Registration

In `Program.cs`:

```csharp
builder.Services.AddNpgsql<GameStoreContext>(connString);
```

Registers context as **scoped** and configures PostgreSQL.

## 4. Lifetime (critical)

| Lifetime | OK for DbContext? |
|----------|-------------------|
| Scoped (per request / scope) | **Yes** — default |
| Singleton | **No** — threading & tracking bugs |
| Transient | Unusual; usually scoped |

Startup code outside a request must **create a scope** — see [data-extensions](data-extensions.md).

## 5. Typical usage (future endpoint pattern)

```csharp
// Illustrative — not wired in GamesEndpoints yet
group.MapGet("/", async (GameStoreContext db) =>
    await db.Games.Include(g => g.Genre).ToListAsync());
```

Minimal APIs can inject `GameStoreContext` directly into handlers.

## 6. Flashcards

1. What two responsibilities does DbContext combine?
2. Why is scoped lifetime the default?
3. What does `DbSet` represent?

← [Section](README.md) · Next → [Migrations](migrations.md)

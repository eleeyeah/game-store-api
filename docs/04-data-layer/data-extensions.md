# DataExtensions — `MigrateDb`

Source: `Data/DataExtensions.cs`

## 1. Purpose

On application startup, apply any **pending EF migrations** so the database schema matches the code.

## 2. Full helper

```csharp
public static void MigrateDb(this WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
    dbContext.Database.Migrate();
}
```

## 3. Line-by-line

### 3.1 Extension on `WebApplication`

- Call site (intended): `app.MigrateDb();` after `builder.Build()`.
- Keeps DB bootstrap out of a bloated `Program.cs`.

### 3.2 `app.Services.CreateScope()`

| Why | Detail |
|-----|--------|
| Root container | `app.Services` is the root `IServiceProvider` |
| DbContext is scoped | Should not be resolved from the root for normal use |
| Scope | Creates a temporary DI scope for startup work |
| `using` | Disposes scope (and scoped services) when done |

### 3.3 `GetRequiredService<GameStoreContext>()`

- Resolves the registered context.
- Throws if not registered — fail fast (e.g. forgot `AddNpgsql`).

### 3.4 `Database.Migrate()`

- Ensures database exists (when provider/permissions allow).
- Applies pending migrations in order.
- Updates `__EFMigrationsHistory`.

## 4. Intended wiring in `Program.cs`

```csharp
var app = builder.Build();

app.MigrateDb();           // not wired yet — see progress docs
app.MapGamesEndpoints();
app.Run();
```

**Current status:** method exists; call site missing.

## 5. Learning vs production

| Learning / local | Production habits |
|------------------|-------------------|
| Auto-migrate on startup is convenient | Prefer explicit migrate step in CI/CD or release job |
| Single local process | Multiple instances may race — often one migrator |

Keep using it while learning; know the tradeoff.

## 6. Flashcards

1. Why `CreateScope` before resolving `GameStoreContext`?
2. What does `Migrate()` consult to find pending work?
3. Difference between calling `MigrateDb` and `dotnet ef database update`?

← [Migrations](migrations.md) · Up → [Section](README.md)

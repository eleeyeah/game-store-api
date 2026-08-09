# Dependency injection

## 1. Why DI here

- Endpoints and startup code **ask** for `GameStoreContext` instead of constructing it.
- Lifetime and connection configuration stay centralized in `Program.cs`.
- Easier to test and swap implementations later (SOLID: Dependency Inversion).

## 2. Registration vs resolution

| Phase | Example |
|-------|---------|
| Register (on `builder.Services`) | `AddNpgsql<GameStoreContext>(connString)` |
| Resolve (from a provider) | `GetRequiredService<GameStoreContext>()` or handler injection |

## 3. Lifetimes

| Lifetime | Instance | Use |
|----------|----------|-----|
| Transient | New every time | Lightweight, stateless |
| Scoped | One per scope (HTTP request) | **DbContext** |
| Singleton | One per app | Config readers, caches (careful) |

## 4. Scopes outside HTTP

Startup migration:

```csharp
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
```

Creates the same kind of scope a request would get, without an HTTP call.

## 5. Injection into Minimal API handlers (preview)

```csharp
group.MapGet("/", async (GameStoreContext db) =>
    await db.Games.ToListAsync());
```

The framework creates a scope per request and injects parameters.

## 6. Flashcards

1. What lifetime should `DbContext` use?
2. Why is resolving scoped services from the root provider discouraged?
3. How does `MigrateDb` solve that?

← [Program](program.md) · Next → [Configuration](configuration.md)

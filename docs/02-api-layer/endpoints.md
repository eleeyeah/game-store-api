# Endpoints (`GamesEndpoints`)

Source: `Endpoints/GamesEndpoints.cs`

## 1. Pattern: static class + extension method

```csharp
public static void MapGamesEndpoints(this WebApplication app)
```

- Keeps `Program.cs` thin: `app.MapGamesEndpoints();`
- Same idea as `MigrateDb` — **extension methods** as composition helpers.

## 2. Route group

```csharp
var group = app.MapGroup("/games");
```

| Idea | Detail |
|------|--------|
| Base path | Every map is relative to `/games` |
| Why | Avoid repeating prefix; easy to add group filters later (auth, etc.) |

## 3. In-memory store (current implementation)

```csharp
private static readonly List<GameDto> Games = [ /* seed data */ ];
```

| Trait | Consequence |
|-------|-------------|
| Static | Shared across all requests; lost on process restart |
| `GameDto` not entity | No EF tracking; Genre is a **string**, not `GenreId` |
| Seed data | StreetFighter, Super Mario, Pokemon |

This is the **implementation behind the API today**. EF models are separate — see [current state](../99-progress/current-state.md).

## 4. Route catalog

### 4.1 `GET /games`

| Item | Value |
|------|--------|
| Map | `group.MapGet("/", () => Games)` |
| Success | `200` + JSON array of `GameDto` |

### 4.2 `GET /games/{id}`

| Item | Value |
|------|--------|
| Map | `group.MapGet("/{id}", …)` |
| Named route | `.WithName("GetGame")` — used by `CreatedAtRoute` |
| Success | `200` + `GameDto` |
| Missing | `404 NotFound` |

```csharp
var game = Games.Find(game => game.Id == id);
return game is null ? Results.NotFound() : Results.Ok(game);
```

### 4.3 `POST /games`

| Item | Value |
|------|--------|
| Body | `CreateGameDto` |
| Id strategy | `Games.Count + 1` (fragile if deletes occur — learning note) |
| Success | `201 Created` via `Results.CreatedAtRoute(GetGameEndpointName, new { id }, game)` |
| Location | Resolves to `GET /games/{id}` by route name |

### 4.4 `PUT /games/{id}`

| Item | Value |
|------|--------|
| Body | Currently `CreateGameDto` (not `UpdateGameDto`) |
| Success | `204 NoContent` |
| Missing | `404` |

Replaces the list item at `FindIndex`.

### 4.5 `DELETE /games/{id}`

| Item | Value |
|------|--------|
| Behavior | `RemoveAll` matching id |
| Success | Always `204 NoContent` (even if nothing deleted — learning note) |

## 5. `Results.*` helpers (recall)

| Helper | Typical status | When |
|--------|----------------|------|
| `Results.Ok(x)` | 200 | Found / list |
| `Results.NotFound()` | 404 | Missing resource |
| `Results.CreatedAtRoute(…)` | 201 + Location | Created |
| `Results.NoContent()` | 204 | Update/delete with empty body |

## 6. Concepts to flashcard

1. What does `MapGroup` buy you?
2. Why name `GetGame` with `WithName`?
3. Why is `Count + 1` a weak id generator?
4. What’s the difference between this list and `DbSet<Game>`?

← [Section](README.md) · Next → [DTOs](dtos.md)

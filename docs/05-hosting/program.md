# Program.cs (composition root)

Source: `Program.cs`

## 1. What a composition root is

The single place that **wires** the application: configuration, DI registrations, middleware/endpoints, startup tasks. Everything else should receive dependencies rather than newing infrastructure.

## 2. Current file walkthrough

### 2.1 Usings

```csharp
using GameStoreApi.Data;
using GameStoreApi.Endpoints;
```

Brings in context registration types and endpoint mapper.

### 2.2 Create the builder

```csharp
var builder = WebApplication.CreateBuilder(args);
```

Loads configuration (`appsettings`, env vars, user secrets, command line), logging, and the DI container.

### 2.3 Register validation

```csharp
builder.Services.AddValidation();
```

Enables automatic validation for Minimal API parameters with data annotations.

### 2.4 Connection string + EF

```csharp
var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddNpgsql<GameStoreContext>(connString);
```

| Step | Meaning |
|------|---------|
| `GetConnectionString("GameStore")` | Reads `ConnectionStrings:GameStore` |
| `AddNpgsql<GameStoreContext>` | Registers EF Core + Npgsql for that context |

### 2.5 Build the app

```csharp
var app = builder.Build();
```

After this, the service provider is built. Further changes to `builder.Services` are too late.

### 2.6 Map endpoints

```csharp
app.MapGamesEndpoints();
```

Registers `/games` routes.

### 2.7 Run

```csharp
app.Run();
```

Blocks and listens (URLs from launchSettings / config).

## 3. Missing piece (intentional learning gap)

After `Build()`, before (or after) mapping endpoints:

```csharp
app.MigrateDb();
```

See [data-extensions](../04-data-layer/data-extensions.md) and [current-state](../99-progress/current-state.md).

## 4. Ideal learning order in this file

```
CreateBuilder
  → Add services (validation, DbContext, future services)
  → Build
  → Startup tasks (MigrateDb, seed data…)
  → Map endpoints / middleware
  → Run
```

## 5. Flashcards

1. What can you do before vs after `Build()`?
2. Where does `"GameStore"` connection string name come from?
3. Why map endpoints on `app` not `builder`?

← [Section](README.md) · Next → [DI](dependency-injection.md)

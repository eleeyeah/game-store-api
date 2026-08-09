# Configuration & environments

## 1. Configuration sources (typical order)

`WebApplication.CreateBuilder` loads (among others):

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. User secrets (Development)
4. Environment variables
5. Command-line args

Later sources override earlier ones.

## 2. Connection string

In `appsettings.json`:

```json
"ConnectionStrings": {
  "GameStore": "Host=localhost;Port=5432;Database=GameStore;Username=postgres;Password=…"
}
```

Read as:

```csharp
builder.Configuration.GetConnectionString("GameStore");
```

**Learning hygiene:** prefer **user secrets** or env vars for real passwords; avoid committing secrets. This project has a `UserSecretsId` in the `.csproj` for that purpose.

## 3. Environments

| Mechanism | Example |
|-----------|---------|
| `ASPNETCORE_ENVIRONMENT` | `Development` (from `launchSettings.json`) |
| `appsettings.Development.json` | Dev-only overrides (logging here today) |

## 4. Launch profiles

`Properties/launchSettings.json`:

| Profile | URLs (local) |
|---------|----------------|
| `http` | `http://localhost:5225` |
| `https` | `https://localhost:7035` + http |

`dotnet run` uses a profile; browser launch optional.

## 5. Flashcards

1. How do you override a connection string without editing `appsettings.json`?
2. What does `UserSecretsId` enable?
3. Which env var selects Development config?

← [DI](dependency-injection.md) · Up → [Section](README.md)

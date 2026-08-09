# Project structure

## 1. Repository layout

```
GameStoreApi/                          # solution / repo root
├── docs/                              # this learning documentation
└── GameStoreApi/                      # web project
    ├── Program.cs                     # composition root
    ├── GameStoreApi.csproj
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── Properties/launchSettings.json
    ├── Endpoints/
    │   └── GamesEndpoints.cs
    ├── Dtos/
    │   ├── GameDto.cs
    │   ├── CreateGameDto.cs
    │   └── UpdateGameDto.cs
    ├── Models/
    │   ├── Game.cs
    │   └── Genre.cs
    ├── Data/
    │   ├── GameStoreContext.cs
    │   └── DataExtensions.cs
    └── Migrations/
        ├── …_InitialCreate.cs
        ├── …_AddStringLengthConstraints.cs
        └── GameStoreContextModelSnapshot.cs
```

## 2. Folder responsibilities

| Folder | Responsibility | Layer |
|--------|----------------|-------|
| `Endpoints/` | HTTP routes and handlers | API |
| `Dtos/` | Request/response contracts | API |
| `Models/` | Persistence entities | Domain / Data |
| `Data/` | DbContext + DB startup helpers | Infrastructure |
| `Migrations/` | Generated schema history | Infrastructure |
| `Properties/` | Launch profiles (URLs, env) | Hosting |

## 3. Packages (`GameStoreApi.csproj`)

| Package | Why |
|---------|-----|
| `Npgsql.EntityFrameworkCore.PostgreSQL` | EF Core provider for PostgreSQL |
| `Microsoft.EntityFrameworkCore.Design` | Design-time tools (`dotnet ef migrations …`); private assets |

Target framework: **net10.0**. Nullable and implicit usings enabled.

## 4. Entry points

| Entry | Role |
|-------|------|
| `Program.cs` | Build services, build app, map endpoints, run |
| `launchSettings.json` | Local URLs (`http://localhost:5225`, HTTPS profile) |

## 5. Naming conventions in this project

- Endpoint mapper: `MapGamesEndpoints`
- DB migrate helper: `MigrateDb`
- Context: `GameStoreContext`
- DTOs: `*Dto` records
- Migrations: timestamp + descriptive name

← [Architecture](architecture.md) · Up → [Section](README.md)

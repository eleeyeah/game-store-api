# 05 — Hosting & composition

How the app is built, configured, and started.

## Contents

| Doc | Purpose |
|-----|---------|
| [program.md](program.md) | `Program.cs` pipeline step by step |
| [dependency-injection.md](dependency-injection.md) | DI lifetimes, registration, scopes |
| [configuration.md](configuration.md) | Connection strings, environments, launch |

## Recall in 30 seconds

- `CreateBuilder` → register services → `Build` → map endpoints → `Run`.
- Npgsql + `GameStoreContext` registered from connection string `GameStore`.
- Validation registered via `AddValidation()`.
- `MigrateDb` not called yet.

← [Docs home](../README.md) · Next → [Program.cs](program.md)

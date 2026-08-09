# 04 — Data layer

EF Core, PostgreSQL, migrations, startup migration helper.

## Contents

| Doc | Purpose |
|-----|---------|
| [dbcontext.md](dbcontext.md) | `GameStoreContext`, `DbSet`s |
| [migrations.md](migrations.md) | Migration workflow, history in this repo |
| [data-extensions.md](data-extensions.md) | `MigrateDb` line-by-line |

## Recall in 30 seconds

- `GameStoreContext` exposes `Games` and `Genres`.
- Migrations: `InitialCreate` → `AddStringLengthConstraints`.
- `MigrateDb` opens a DI **scope**, resolves context, calls `Database.Migrate()`.
- Helper exists; **not yet called** from `Program.cs`.

← [Docs home](../README.md) · Next → [DbContext](dbcontext.md)

using GameStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApi.Data;

// Startup helpers for database initialization.
public static class DataExtensions
{
    // On startup: open a Dep Inj scope, get the DbContext, apply pending migrations.
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        // This is the connection string used to connect to the database
        var connString =
            builder.Configuration
                .GetConnectionString(
                    "GameStore");


        // Registers GameStoreContext with the Npgsql provider (no DB call yet).
        // Lifetime is Scoped: one DbContext per request, created and disposed with the request.
        // DbContext is not thread-safe, so sharing one across requests would cause concurrency bugs.
        // Physical DB connections are still pooled/reused by Npgsql; we do not keep a long-lived DbContext.
        builder.Services.AddNpgsql<GameStoreContext>(
            connString,
            // The optionsAction is a lambda function that configures the DbContext
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                // TODO refactor later
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Action" },
                        new Genre { Name = "Adventure" },
                        new Genre { Name = "RPG" },
                        new Genre { Name = "Strategy" },
                        new Genre { Name = "Simulation" }
                    );
                    context.SaveChanges();
                    Console.WriteLine("Genres seeded.");
                }
            })
        );
    }
}
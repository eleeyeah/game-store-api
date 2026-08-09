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
}
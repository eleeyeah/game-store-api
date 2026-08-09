using GameStoreApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApi.Data;

/// Context declaration for the database. What it does is to define the tables,
/// where DbContext is the base class from EF and GameStoreContext is the derived class
public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    /// Entity sets a map to tables and are used for queries and updates.
    /// This is how we define the tables in the database using EF Core.
    /// We use the object DbSet to save and query data from the database
    public DbSet<Game> Games => Set<Game>();
    
    public DbSet<Genre> Genres => Set<Genre>();

}
namespace GameStoreApi.Models;

public class Game
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public Genre? Genre { get; set; }  // Nullable because Genre is an optional relationship in the database
    
    public int GenreId { get; set; } // We still need a foreign key property to establish the relationship in the database
    
    public decimal Price { get; set; }
    
    public DateOnly ReleaseDate { get; set; }
}
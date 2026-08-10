using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Models;

public class Game
{
    public int Id { get; init; }
    
    [MaxLength(50)]
    public required string Name { get; set; }
    
    public Genre? Genre { get; init; }  // We can use nullable because Genre is an optional relationship in the database
    
    public int GenreId { get; set; } // We still need a foreign key property to establish the relationship in the database
    
    [Range(0, 1000)]
    public decimal Price { get; set; }
    
    public DateOnly ReleaseDate { get; set; }
}
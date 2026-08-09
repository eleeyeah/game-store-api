using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Models;

public class Genre
{
    public int Id { get; init; }
    
    [MaxLength(20)]
    public required string Name { get; init; }
}
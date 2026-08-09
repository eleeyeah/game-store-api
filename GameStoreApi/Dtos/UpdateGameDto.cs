using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Dtos;

public record UpdateGameDto(
    [Required][StringLength(50)] string Name,
    [Required][StringLength(20)] string Genre,
    [Range(1, 999.99)] decimal Price,
    DateOnly ReleaseDate
    );
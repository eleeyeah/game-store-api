using System.ComponentModel.DataAnnotations;

namespace GameStoreApi.Dtos;

public record UpdateGameDto(
    [Required][StringLength(50)] string Name,
    [Range(1, 50)] int GenreId,
    [Range(1, 999.99)] decimal Price,
    DateOnly ReleaseDate
    );
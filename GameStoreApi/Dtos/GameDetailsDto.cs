namespace GameStoreApi.Dtos;

// A DTO is a data transfer object used to transfer data between layers

public record GameDetailsDto(
    int Id,
    string Name,
    int GenreId,
    decimal Price,
    DateOnly ReleaseDate
    );
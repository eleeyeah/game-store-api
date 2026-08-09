namespace GameStoreApi.Dtos;

// A DTO is a data transfer object used to transfer data between layers

public record GameDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate
    );
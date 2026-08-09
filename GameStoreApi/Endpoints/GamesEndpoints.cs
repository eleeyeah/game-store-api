using GameStoreApi.Dtos;

namespace GameStoreApi.Endpoints;

public static class GamesEndpoints
{
    private const string GetGameEndpointName = "GetGame";
    
    private static readonly List<GameDto> Games = [
        new (1, "StreetFighter", "Fighting", 100.00M, new DateOnly(2023, 1, 1)),
        new (2, "Super Mario", "Platform", 200.00M, new DateOnly(2022, 12, 15)),
        new (3, "Pokemon", "RPG", 300.00M, new DateOnly(2022, 11, 20))
    ];

    public static void MapGamesEndpoints(this WebApplication app) // this is a static method to define the endpoints
    {
        var group = app.MapGroup("/games"); // /games is the base path for all the endpoints in this group
        // GET /games
        group.MapGet("/", () => Games); // group. var is replacing the app.

//GET /games/{id}
        group.MapGet("/{id}", (int id) =>
            {
                var game = Games.Find(game => game.Id == id);
                return game is null ? Results.NotFound() : Results.Ok(game);
            })
            .WithName(GetGameEndpointName);

// POST /games
        group.MapPost("/", (CreateGameDto newGame) =>
        {
            
            GameDto game = new(
                Games.Count + 1,
                newGame.Name,
                newGame.Genre,
                newGame.Price,
                newGame.ReleaseDate
            );

            Games.Add(game);

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
        });

// PUT /games/{id}
        group.MapPut("/{id}", (int id, CreateGameDto updatedGame) =>
        {
            var index = Games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            Games[index] = new GameDto(
                id, 
                updatedGame.Name,
                updatedGame.Genre,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );
            return Results.NoContent();
        });

// DELETE /games/{id}
        group.MapDelete("/{id}", (int id) =>
        {
            Games.RemoveAll(game => game.Id == id);
            return Results.NoContent();
        });
    }
}
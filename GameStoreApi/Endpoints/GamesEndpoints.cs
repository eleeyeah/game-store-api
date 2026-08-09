using GameStoreApi.Data;
using GameStoreApi.Dtos;
using GameStoreApi.Models;

namespace GameStoreApi.Endpoints;

public static class GamesEndpoints
{
    private const string GetGameEndpointName = "GetGame";

    private static readonly List<GameDto> Games =
    [
        new(1, "StreetFighter", "Fighting", 100.00M, new DateOnly(2023, 1, 1)),
        new(2, "Super Mario", "Platform", 200.00M, new DateOnly(2022, 12, 15)),
        new(3, "Pokemon", "RPG", 300.00M, new DateOnly(2022, 11, 20))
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
        group.MapPost("/", (CreateGameDto newGame, GameStoreContext dbContext) =>
        {
            Game game = new()
            {
                Name = newGame.Name,
                GenreId = newGame.GenreId,
                Price = newGame.Price,
                ReleaseDate = newGame.ReleaseDate
            };
            
            // insert into db and save 
            dbContext.Games.Add(game);
            dbContext.SaveChanges();

            GameDetailsDto gameDto = new(
                game.Id,
                game.Name,
                game.GenreId,
                game.Price,
                game.ReleaseDate
            );

            return Results.CreatedAtRoute(GetGameEndpointName, new { id = gameDto.Id }, gameDto);
        });

// PUT /games/{id}
        group.MapPut("/{id}", (int id, CreateGameDto updatedGame) =>
        {
            var index = Games.FindIndex(game => game.Id == id);

            if (index == -1)
            {
                return Results.NotFound();
            }

            /*Games[index] = new GameDto(
                id,
                updatedGame.Name,
                updatedGame.GenreId,
                updatedGame.Price,
                updatedGame.ReleaseDate
            );*/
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
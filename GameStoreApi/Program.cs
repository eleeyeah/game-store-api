using GameStoreApi.Data;
using GameStoreApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// This will add validation to the endpoints. It will automatically validate the request body and return a 400 Bad Request if the model is invalid.
builder.Services.AddValidation();

// This is the connection string used to connect to the database
var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddNpgsql<GameStoreContext>(connString);


var app = builder.Build();

app.MapGamesEndpoints();

app.Run();  
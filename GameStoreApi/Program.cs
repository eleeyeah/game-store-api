using GameStoreApi.Data;
using GameStoreApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// This will add validation to the endpoints.
// It will automatically validate the request body and return a 400 Bad Request if the model is invalid
builder.Services.AddValidation();

// This is the connection string used to connect to the database
var connString = builder.Configuration.GetConnectionString("GameStore");

builder.Services.AddNpgsql<GameStoreContext>(connString);


var app = builder.Build();

// This will map the endpoints to the application and add the validation middleware
app.MapGamesEndpoints(); 

// This will migrate the database to the latest version. It will create the database if it does not exist and apply any pending migrations.
app.MigrateDb();

app.Run();  
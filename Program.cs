using MinimalAPI.Data;
using MinimalAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddSqlite<MinimalAPI.Data.ComputerStoreContext>(builder.Configuration.GetConnectionString("ComputerDB"));
builder.AddDatabase();

var app = builder.Build();
app.MapComputerEndpoitns();
app.MigrateDatabase();

app.MapGet("/games", () => "hello");

app.Run();

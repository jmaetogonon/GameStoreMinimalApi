using GameStoreMinimal.Api.Data;
using GameStoreMinimal.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

var connString = "Data Source=localhost;Initial Catalog=GameStoreMinimalApi;TrustServerCertificate=True;MultipleActiveResultSets=True;User ID=sa;Password=p@ssw0rd";

builder.Services.AddDbContext<GameStoreContext>(options =>
{
    options.UseSqlServer(connString);
});

var app = builder.Build();

app.MapGamesEndpoints();

app.Run();
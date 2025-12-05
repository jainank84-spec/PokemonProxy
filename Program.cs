using PokemonProxy.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient<PokemonService>();
builder.Services.AddScoped<PokemonService>();

var app = builder.Build();

// --------------------- LIST ENDPOINT (MAX 10) ---------------------
app.MapGet("/pokemon/list", async (PokemonService service) =>
{
    var result = await service.GetPokemonListAsync(limit: 10);
    return Results.Ok(result);
});

// --------------------- SEARCH ENDPOINT ----------------------------
app.MapGet("/pokemon/search/{nameOrId}", async (string nameOrId, PokemonService service) =>
{
    var result = await service.SearchPokemonByNameAsync(nameOrId);

    return result is null
        ? Results.NotFound(new { message = "Pokemon not found" })
        : Results.Ok(result);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

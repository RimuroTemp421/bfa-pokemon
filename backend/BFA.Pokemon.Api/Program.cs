using System.Net.Http.Json;
using Microsoft.OpenApi.Models;
using BFA.Pokemon.Api.Services;
using BFA.Pokemon.Api.Models;

var builder = WebApplication.CreateBuilder(args);

// 🔧 Configuración de CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // URL del frontend Angular
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BFA Pokemon API", Version = "v1" });
});

builder.Services.AddHttpClient<IPokeClient, PokeClient>();
builder.Services.AddSingleton<ICacheService, InMemoryCacheService>();
builder.Services.AddSingleton<SuggestionService>();

var app = builder.Build();

// 🔧 Activar middleware de CORS
app.UseCors(MyAllowSpecificOrigins);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/pokemon", async (
    string? search,
    string? type,
    string? ability,
    int? page,
    int? pageSize,
    IPokeClient poke,
    ICacheService cache) =>
{
    var pageVal = page ?? 1;
    var pageSizeVal = pageSize ?? 20;

    var key = $"pokemon:list:search={search ?? ""}:type={type ?? ""}:ability={ability ?? ""}:page={pageVal}:size={pageSizeVal}";
    var cached = await cache.GetAsync<PokemonListResponse>(key);
    if (cached is not null) return Results.Ok(cached);

    var result = await poke.GetPokemonListAsync(search, type, ability, pageVal, pageSizeVal);
    await cache.SetAsync(key, result, TimeSpan.FromMinutes(30));
    return Results.Ok(result);
});

app.MapGet("/api/pokemon/{nameOrId}", async (string nameOrId, IPokeClient poke, ICacheService cache) =>
{
    var key = $"pokemon:detail:{nameOrId.ToLower()}";
    var cached = await cache.GetAsync<PokemonDetail>(key);
    if (cached is not null) return Results.Ok(cached);

    var result = await poke.GetPokemonDetailAsync(nameOrId);
    await cache.SetAsync(key, result, TimeSpan.FromHours(1));
    return Results.Ok(result);
});

app.MapGet("/api/suggestions", async (
    string q,
    string? type,
    string? ability,
    int? limit,
    SuggestionService sugg,
    IPokeClient poke,
    ICacheService cache) =>
{
    if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
        return Results.Ok(Array.Empty<SuggestionResult>());

    var limitVal = limit ?? 10;

    var key = $"suggest:q={q.ToLower()}:type={type ?? ""}:ability={ability ?? ""}:limit={limitVal}";
    var cached = await cache.GetAsync<List<SuggestionResult>>(key);
    if (cached is not null) return Results.Ok(cached);

    var catalogKey = "catalog:names";
    var names = await cache.GetAsync<List<string>>(catalogKey);
    if (names is null)
    {
        names = await poke.GetAllPokemonNamesAsync();
        await cache.SetAsync(catalogKey, names, TimeSpan.FromHours(12));
    }

    var scored = await sugg.GetSuggestionsAsync(q, type, ability, names, poke, limitVal);
    await cache.SetAsync(key, scored, TimeSpan.FromMinutes(5));
    return Results.Ok(scored);
});

app.Run();

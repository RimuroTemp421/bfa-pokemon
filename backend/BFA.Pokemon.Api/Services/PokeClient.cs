using System.Net.Http.Json;
using BFA.Pokemon.Api.Models;

namespace BFA.Pokemon.Api.Services;
public class PokeClient : IPokeClient
{
    private readonly HttpClient _http;
    public PokeClient(HttpClient http) { _http = http; _http.BaseAddress = new Uri("https://pokeapi.co/api/v2/"); }

    public async Task<PokemonListResponse> GetPokemonListAsync(string? search, string? type, string? ability, int page, int pageSize)
    {
        var offset = Math.Max(0, (page - 1) * pageSize);
        var baseResp = await _http.GetFromJsonAsync<PokeListDto>($"pokemon?offset={offset}&limit={pageSize}");
        var items = (baseResp?.Results ?? new()).Select(r => new PokemonListItem(r.Name, r.Url)).ToList();

        if (!string.IsNullOrWhiteSpace(search))
            items = items.Where(i => i.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(type))
        {
            var set = await GetByTypeAsync(type);
            items = items.Where(i => set.Contains(i.Name)).ToList();
        }
        if (!string.IsNullOrWhiteSpace(ability))
        {
            var set = await GetByAbilityAsync(ability);
            items = items.Where(i => set.Contains(i.Name)).ToList();
        }

        return new PokemonListResponse { Count = baseResp?.Count ?? items.Count, Page = page, PageSize = pageSize, Results = items };
    }

    public async Task<PokemonDetail> GetPokemonDetailAsync(string nameOrId)
    {
        var dto = await _http.GetFromJsonAsync<PokemonDetailDto>($"pokemon/{nameOrId.ToLower()}");
        return new PokemonDetail
        {
            Id = dto.Id,
            Name = dto.Name,
            Height = dto.Height,
            Weight = dto.Weight,
            Types = dto.Types.Select(t => t.Type.Name).ToList(),
            Abilities = dto.Abilities.Select(a => a.Ability.Name).ToList(),
            Sprite = dto.Sprites?.FrontDefault ?? ""
        };
    }

    public async Task<List<string>> GetAllPokemonNamesAsync()
    {
        var dto = await _http.GetFromJsonAsync<PokeListDto>("pokemon?limit=20000");
        return dto?.Results.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? new();
    }

    public async Task<HashSet<string>> GetByTypeAsync(string type)
    {
        var dto = await _http.GetFromJsonAsync<TypeDto>($"type/{type.ToLower()}");
        return dto?.Pokemon.Select(p => p.Pokemon.Name).ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new();
    }

    public async Task<HashSet<string>> GetByAbilityAsync(string ability)
    {
        var dto = await _http.GetFromJsonAsync<AbilityDto>($"ability/{ability.ToLower()}");
        return dto?.Pokemon.Select(p => p.Pokemon.Name).ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new();
    }

    // DTO classes (internos)
    private record PokeListDto(int Count, List<PokeListItemDto> Results);
    private record PokeListItemDto(string Name, string Url);
    private class PokemonDetailDto { public int Id; public string Name=""; public int Height; public int Weight; public SpriteDto? Sprites; public List<TypeSlotDto> Types = new(); public List<AbilitySlotDto> Abilities = new(); }
    private record SpriteDto(string? FrontDefault);
    private record TypeSlotDto(NamedDto Type);
    private record AbilitySlotDto(NamedDto Ability);
    private record NamedDto(string Name, string Url);
    private class TypeDto { public List<TypePokemonWrapper> Pokemon { get; set; } = new(); }
    private record TypePokemonWrapper(NamedDto Pokemon);
    private class AbilityDto { public List<AbilityPokemonWrapper> Pokemon { get; set; } = new(); }
    private record AbilityPokemonWrapper(NamedDto Pokemon);
}

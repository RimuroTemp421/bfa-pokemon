using BFA.Pokemon.Api.Models;

namespace BFA.Pokemon.Api.Services;
public interface IPokeClient
{
    Task<PokemonListResponse> GetPokemonListAsync(string? search, string? type, string? ability, int page, int pageSize);
    Task<PokemonDetail> GetPokemonDetailAsync(string nameOrId);
    Task<List<string>> GetAllPokemonNamesAsync();
    Task<HashSet<string>> GetByTypeAsync(string type);
    Task<HashSet<string>> GetByAbilityAsync(string ability);
}

namespace BFA.Pokemon.Api.Models;
public record PokemonListItem(string Name, string Url);
public class PokemonListResponse { public int Count { get; set; } public int Page { get; set; } public int PageSize { get; set; } public List<PokemonListItem> Results { get; set; } = new(); }
public class PokemonDetail { public int Id { get; set; } public string Name { get; set; } = ""; public int Height { get; set; } public int Weight { get; set; } public List<string> Types { get; set; } = new(); public List<string> Abilities { get; set; } = new(); public string Sprite { get; set; } = ""; }
public record SuggestionResult(string Name, double Score);

using BFA.Pokemon.Api.Models;

namespace BFA.Pokemon.Api.Services;
public class SuggestionService
{
    public async Task<List<SuggestionResult>> GetSuggestionsAsync(string q, string? type, string? ability, List<string> catalogNames, IPokeClient poke, int limit = 10)
    {
        q = q.Trim().ToLowerInvariant();
        var candidates = catalogNames.Where(n =>
            n.StartsWith(q, StringComparison.OrdinalIgnoreCase) ||
            n.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Take(500).ToList();

        HashSet<string>? byType = null, byAbility = null;
        if (!string.IsNullOrWhiteSpace(type)) byType = await poke.GetByTypeAsync(type);
        if (!string.IsNullOrWhiteSpace(ability)) byAbility = await poke.GetByAbilityAsync(ability);

        var scored = new List<SuggestionResult>();
        foreach (var name in candidates)
        {
            double score = 0;
            if (name.StartsWith(q, StringComparison.OrdinalIgnoreCase)) score += 5;
            if (name.Contains(q, StringComparison.OrdinalIgnoreCase)) score += 3;
            score += 2 * FuzzySimilarity(name, q);
            if (byType is not null && byType.Contains(name)) score += 1;
            if (byAbility is not null && byAbility.Contains(name)) score += 1;
            scored.Add(new SuggestionResult(name, Math.Round(score, 4)));
        }

        return scored.OrderByDescending(s => s.Score).ThenBy(s => s.Name).Take(limit).ToList();
    }

    private static double FuzzySimilarity(string a, string b)
    {
        a = a.ToLowerInvariant();
        b = b.ToLowerInvariant();
        int d = Levenshtein(a, b);
        int maxLen = Math.Max(a.Length, b.Length);
        if (maxLen == 0) return 1;
        return 1.0 - (double)d / maxLen;
    }

    private static int Levenshtein(string s, string t)
    {
        var n = s.Length; var m = t.Length;
        var dp = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) dp[i, 0] = i;
        for (int j = 0; j <= m; j++) dp[0, j] = j;
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
            {
                int cost = s[i - 1] == t[j - 1] ? 0 : 1;
                dp[i, j] = Math.Min(Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1), dp[i - 1, j - 1] + cost);
            }
        return dp[n, m];
    }
}

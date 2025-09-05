using System.Collections.Concurrent;
using System.Text.Json;

namespace BFA.Pokemon.Api.Services;
public class InMemoryCacheService : ICacheService
{
    private class Entry { public string Json = ""; public DateTime ExpireAt; }
    private readonly ConcurrentDictionary<string, Entry> _map = new();

    public Task<T?> GetAsync<T>(string key)
    {
        if (_map.TryGetValue(key, out var e) && e.ExpireAt > DateTime.UtcNow)
            return Task.FromResult(JsonSerializer.Deserialize<T>(e.Json));
        return Task.FromResult(default(T));
    }

    public Task SetAsync<T>(string key, T data, TimeSpan ttl)
    {
        var json = JsonSerializer.Serialize(data);
        _map[key] = new Entry { Json = json, ExpireAt = DateTime.UtcNow.Add(ttl) };
        return Task.CompletedTask;
    }
}

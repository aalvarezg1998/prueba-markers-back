using LoanSystem.Application.Ports.Output;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace LoanSystem.Infrastructure.Cache;

/// <summary>
/// Servicio de caché en memoria
/// </summary>
public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;
    private readonly HashSet<string> _cacheKeys;
    private readonly object _lock = new();

    public MemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
        _cacheKeys = new HashSet<string>();
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        if (_cache.TryGetValue(key, out T? value))
        {
            return Task.FromResult(value);
        }

        return Task.FromResult<T?>(null);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
    {
        var cacheOptions = new MemoryCacheEntryOptions();

        if (expiration.HasValue)
        {
            cacheOptions.SetAbsoluteExpiration(expiration.Value);
        }
        else
        {
            cacheOptions.SetAbsoluteExpiration(TimeSpan.FromMinutes(10)); // Default: 10 minutos
        }

        // Callback para remover la key del tracking cuando expire
        cacheOptions.RegisterPostEvictionCallback((k, v, r, s) =>
        {
            lock (_lock)
            {
                _cacheKeys.Remove(k.ToString()!);
            }
        });

        _cache.Set(key, value, cacheOptions);

        lock (_lock)
        {
            _cacheKeys.Add(key);
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _cache.Remove(key);

        lock (_lock)
        {
            _cacheKeys.Remove(key);
        }

        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
    {
        List<string> keysToRemove;

        lock (_lock)
        {
            keysToRemove = _cacheKeys
                .Where(k => k.StartsWith(prefix))
                .ToList();
        }

        foreach (var key in keysToRemove)
        {
            _cache.Remove(key);
        }

        lock (_lock)
        {
            foreach (var key in keysToRemove)
            {
                _cacheKeys.Remove(key);
            }
        }

        return Task.CompletedTask;
    }
}

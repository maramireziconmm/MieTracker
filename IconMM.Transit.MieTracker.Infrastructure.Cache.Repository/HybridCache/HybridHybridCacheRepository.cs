using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Infrastructure.Cache.Repository.HybridCache;

public class HybridHybridCacheRepository : IHybridCacheRepository
{
    private readonly Microsoft.Extensions.Caching.Hybrid.HybridCache _cache;
    private readonly ILogger<HybridHybridCacheRepository> _logger;

    public HybridHybridCacheRepository(Microsoft.Extensions.Caching.Hybrid.HybridCache cache,
        ILogger<HybridHybridCacheRepository> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<T?> GetOrCreateAsync<T>(string key,
        Func<Task<T>> factory,
        TimeSpan expiration,
        string[] tags,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new HybridCacheEntryOptions
            {
                Expiration = expiration,
                LocalCacheExpiration = expiration
            };

            async ValueTask<string> JsonFactory(CancellationToken cancel)
            {
                var value = await factory();
                return JsonConvert.SerializeObject(value);
            }

            var cacheResult = await _cache.GetOrCreateAsync(
                key,
                JsonFactory,
                options,
                tags,
                cancellationToken
            );

            if (string.IsNullOrEmpty(cacheResult))
                return default;

            return JsonConvert.DeserializeObject<T>(cacheResult);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[{className}] Error while getting cached values", GetType().Name);
            return default;
        }
    }
}
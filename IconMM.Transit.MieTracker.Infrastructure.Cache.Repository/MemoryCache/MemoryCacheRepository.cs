using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Infrastructure.Cache.Repository.MemoryCache;

public class MemoryCacheRepository : IMemoryCacheRepository
{
    private readonly ILogger<MemoryCacheRepository> _logger;
    private readonly IMemoryCache _memoryCache;

    public MemoryCacheRepository(IMemoryCache memoryCache, ILogger<MemoryCacheRepository> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public Task Add<T>(string key, T entity, int absoluteExpirationRelativeToNowInMinutes)
    {
        var memoryCacheEntryOptions = new MemoryCacheEntryOptions();

        if (absoluteExpirationRelativeToNowInMinutes > 0)
            memoryCacheEntryOptions.AbsoluteExpirationRelativeToNow =
                TimeSpan.FromMinutes(absoluteExpirationRelativeToNowInMinutes);

        memoryCacheEntryOptions.RegisterPostEvictionCallback((keyDic, value, reason, _) =>
        {
            _logger.LogInformation(
                "Cache evicted - Key: {Key}, Type: {Type}, Reason: {Reason}, Time: {Time}",
                keyDic,
                value?.GetType().Name ?? "null",
                reason,
                DateTime.UtcNow
            );
        });

        _memoryCache.Set(key, entity, memoryCacheEntryOptions);
        return Task.CompletedTask;
    }

    public Task<T?> Get<T>(string key)
    {
        return Task.FromResult(_memoryCache.Get<T>(key));
    }
}
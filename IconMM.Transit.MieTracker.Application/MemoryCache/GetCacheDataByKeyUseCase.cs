using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.MemoryCache;

public class GetCachedDataByKeyUseCase : IGetCachedDataByKeyUseCase
{
    private readonly IMemoryCacheRepository _cache;

    public GetCachedDataByKeyUseCase(IMemoryCacheRepository cache)
    {
        _cache = cache;
    }

    public async Task<T?> ExecuteAsync<T>(string key)
    {
        return await _cache.Get<T>(key);
    }
}
using IconMM.Transit.MieTracker.Domain.Application.HybridCache;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.HybridCache;

public class GetCachedValueByKeyUseCase : IGetCachedValueByKeyUseCase
{
    private readonly IHybridCacheRepository _hybridCacheRepository;

    public GetCachedValueByKeyUseCase(IHybridCacheRepository hybridCacheRepository)
    {
        _hybridCacheRepository = hybridCacheRepository;
    }

    public async Task<List<T>> ExecuteAsync<T>(string key,
        string[] tags,
        Func<Task<List<T>>> factory,
        CancellationToken cancellationToken)
    {
        var entities = await _hybridCacheRepository.GetOrCreateAsync(
            key,
            factory,
            TimeSpan.FromMinutes(10),
            cancellationToken: cancellationToken,
            tags: tags
        );
        return entities ?? [];
    }
}
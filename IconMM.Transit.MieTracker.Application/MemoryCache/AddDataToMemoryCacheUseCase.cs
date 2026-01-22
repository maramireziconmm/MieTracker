using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.MemoryCache;

public class AddDataToMemoryCacheUseCase : IAddDataToMemoryCacheUseCase
{
    private readonly IMemoryCacheRepository _cache;
    private readonly ILogger<AddDataToMemoryCacheUseCase> _logger;

    public AddDataToMemoryCacheUseCase(IMemoryCacheRepository memoryCache, ILogger<AddDataToMemoryCacheUseCase> logger)
    {
        _cache = memoryCache;
        _logger = logger;
    }

    public Task ExecuteAsync<T>(string key, T entity, int expirationInMinutes)
    {
        // TODO: AGREGAR ESTO PARA QUE HAGA LOG EN OTRO ARCHIVO
        _logger.LogInformation("Adding data to memory cache with key: {Key} and expiration: {Expiration} minutes", 
            key, expirationInMinutes);
        return _cache.Add(key, entity, expirationInMinutes);
    }
}
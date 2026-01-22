using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class GetTriggersByExternalSystemIdUseCase : IGetTriggersByExternalSystemIdUseCase
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly ITriggerQueryService _triggerQueryService;
    private readonly int _cacheMinutes;

    public GetTriggersByExternalSystemIdUseCase(
        ITriggerQueryService triggerQueryService,
        IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase, 
        IConfiguration configuration)
    {
        _triggerQueryService = triggerQueryService;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        int.TryParse(configuration["Cache:GetTriggersByExternalSystemIdUseCase"] 
                     ?? configuration["Cache:BaseExpirationInMinutes"]!, out _cacheMinutes);
    }

    public async Task<List<TriggerEntity>> ExecuteAsync(int externalSystemId)
    {
        var cacheKey = $"TriggersByExternalSystemId:{externalSystemId}";

        // Intentar leer de cache
        var cached = await _getCachedDataByKeyUseCase.ExecuteAsync<List<TriggerEntity>>(cacheKey);
        if (cached is not null) return cached;

        // Si no hay cache, consultar DB via QueryService
        var triggers = await _triggerQueryService.GetAllTriggersByExternalSystemIdAsync(externalSystemId);

        // Guardar en cache por 1 minuto para evitar peticiones repetidas
        await _addDataToMemoryCacheUseCase.ExecuteAsync(cacheKey, triggers, _cacheMinutes);

        return triggers;
    }
}
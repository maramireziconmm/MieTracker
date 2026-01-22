using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetControlPointByNemonicUseCase : IGetControlPointByNemonicUseCase
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly IControlPointQueryService _controlPointQueryService;
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly int _cacheMinutes;

    public GetControlPointByNemonicUseCase(IControlPointQueryService controlPointQueryService,
        IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase,
        IConfiguration configuration)
    {
        _controlPointQueryService = controlPointQueryService;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        int.TryParse(configuration["Cache:GetControlPointByNemonicUseCase"] 
                     ?? configuration["Cache:BaseExpirationInMinutes"]!, out _cacheMinutes);
    }

    public async Task<ControlPointEntity?> ExecuteAsync(string nemonic)
    {
        var cachedData = await _getCachedDataByKeyUseCase.ExecuteAsync<ControlPointEntity?>(nemonic);
        if (cachedData is not null) return cachedData;

        var entity = await _controlPointQueryService.GetByNemonicIdAsync(nemonic);
        await _addDataToMemoryCacheUseCase.ExecuteAsync(nemonic, entity, _cacheMinutes);
        return entity;
    }
}
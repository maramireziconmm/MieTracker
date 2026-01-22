using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class GetAllMiesFromMieTrackingUseCase : IGetAllMiesFromMieTrackingUseCase
{
    private readonly IMieQueryService _mieQueryService;

    public GetAllMiesFromMieTrackingUseCase(IMieQueryService mieQueryService)
    {
        _mieQueryService = mieQueryService;
    }

    public async Task<List<MieEntity>> ExecuteAsync()
    {
        return await _mieQueryService.GetAllAsync();
    }
}
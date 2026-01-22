using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class GetAllTrainsFromTransitUseCase : IGetAllTrainsFromTransitUseCase
{
    private readonly IServiciosQueryService _serviciosQueryService;

    public GetAllTrainsFromTransitUseCase(IServiciosQueryService serviciosQueryService)
    {
        _serviciosQueryService = serviciosQueryService;
    }

    public async Task<List<TrainEntity>> ExecuteAsync()
    {
        return await _serviciosQueryService.GetAllAsync();
    }
}
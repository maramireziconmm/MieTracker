using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllTrainRoutesFromTransitUseCase : IGetAllTrainRoutesFromTransitUseCase
{
    private readonly IServiciosRecorridoQueryService _serviciosRecorridoQueryService;

    public GetAllTrainRoutesFromTransitUseCase(IServiciosRecorridoQueryService serviciosRecorridoQueryService)
    {
        _serviciosRecorridoQueryService = serviciosRecorridoQueryService;
    }

    public async Task<List<TrainRouteEntity>> ExecuteAsync()
    {
        return await _serviciosRecorridoQueryService.GetAllAsync();
    }
}
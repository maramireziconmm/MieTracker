using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Configuration;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllStreamTrainRoutesFromTransitUseCase : IGetAllStreamTrainRoutesFromTransitUseCase
{
    private readonly IServiciosRecorridoQueryService _serviciosRecorridoQueryService;

    public GetAllStreamTrainRoutesFromTransitUseCase(IServiciosRecorridoQueryService serviciosRecorridoQueryService)
    {
        _serviciosRecorridoQueryService = serviciosRecorridoQueryService;
    }

    public IAsyncEnumerable<TrainRouteEntity> ExecuteAsync(int batchSize = 10_000)
    {
        return _serviciosRecorridoQueryService.GetAllStreamAsync(batchSize);
    }
}
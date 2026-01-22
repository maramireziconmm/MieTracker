using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class GetAllTrainsFromMieTrackingUseCase : IGetAllTrainsFromMieTrackingUseCase
{
    private readonly ITrainQueryService _trainQueryService;

    public GetAllTrainsFromMieTrackingUseCase(ITrainQueryService trainQueryService)
    {
        _trainQueryService = trainQueryService;
    }

    public async Task<List<TrainEntity>> ExecuteAsync()
    {
        return await _trainQueryService.GetAllAsync();
    }
}
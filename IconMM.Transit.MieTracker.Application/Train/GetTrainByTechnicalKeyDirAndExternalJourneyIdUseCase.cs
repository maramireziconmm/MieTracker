using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class
    GetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase : IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
{
    private readonly ITrainQueryService _trainQueryService;

    public GetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase(ITrainQueryService trainQueryService)
    {
        _trainQueryService = trainQueryService;
    }

    public async Task<TrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId)
    {
        return await _trainQueryService.GetByTechnicalKeyDirAndExternalJourneyIdAsync(technicalKey, direction,
            journeyExternalId);
    }
}
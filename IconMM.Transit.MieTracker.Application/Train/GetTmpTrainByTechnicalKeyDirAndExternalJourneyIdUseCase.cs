using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class
    GetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase : IGetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
{
    private readonly ITempTrainQueryService _tempTrainQueryService;

    public GetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase(ITempTrainQueryService tempTrainQueryService)
    {
        _tempTrainQueryService = tempTrainQueryService;
    }

    public async Task<TempTrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId)
    {
        var tmpTrain = await _tempTrainQueryService.GetByTrainLineAndDirectionAsync(
            technicalKey,
            direction,
            journeyExternalId
        );

        if (tmpTrain is not null) return tmpTrain;
        return null;
    }
}
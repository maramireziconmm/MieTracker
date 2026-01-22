using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TempTrain;

public class GetIfGotTmpTrainUseCase : IGetIfGotTmpTrainUseCase
{
    private readonly ITempTrainQueryService _tempTrainQueryService;

    public GetIfGotTmpTrainUseCase(ITempTrainQueryService tempTrainQueryService)
    {
        _tempTrainQueryService = tempTrainQueryService;
    }

    public async Task<TempTrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId)
    {
        return await _tempTrainQueryService.GetByTrainLineAndDirectionAsync(technicalKey, direction, journeyExternalId);
    }
}
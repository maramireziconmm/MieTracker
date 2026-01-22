using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class GetTrainByTechnicalKeyAndDirUseCase : IGetTrainByTechnicalKeyAndDirUseCase
{
    private readonly ITrainQueryService _trainQueryService;

    public GetTrainByTechnicalKeyAndDirUseCase(ITrainQueryService trainQueryService)
    {
        _trainQueryService = trainQueryService;
    }

    public async Task<TrainEntity?> ExecuteAsync(string technicalKey, Direction direction)
        => await _trainQueryService.GetByTechnicalKeyAndDirAsync(technicalKey, direction);
}
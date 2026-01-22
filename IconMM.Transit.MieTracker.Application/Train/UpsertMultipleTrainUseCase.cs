using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Train;

public class UpsertMultipleTrainUseCase : IUpsertMultipleTrainUseCase
{
    private readonly ITrainRepository _trainRepository;

    public UpsertMultipleTrainUseCase(ITrainRepository trainRepository)
    {
        _trainRepository = trainRepository;
    }

    public async Task<List<TrainEntity>> ExecuteAsync(List<TrainEntity> entities)
    {
        return await _trainRepository.UpsertMultiple(entities);
    }
}
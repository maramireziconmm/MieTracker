using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Train;

public class DeleteMultipleTrainUseCase : IDeleteMultipleTrainUseCase
{
    private readonly ITrainRepository _trainRepository;

    public DeleteMultipleTrainUseCase(ITrainRepository trainRepository)
    {
        _trainRepository = trainRepository;
    }

    public async Task<bool> ExecuteAsync(List<TrainEntity> entities)
    {
        return await _trainRepository.DeleteMultiple(entities);
    }
}
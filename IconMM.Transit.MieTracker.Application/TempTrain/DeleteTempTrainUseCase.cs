using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.TempTrain;

public class DeleteTempTrainUseCase : IDeleteTempTrainUseCase
{
    private readonly ITempTrainRepository _tempTrainRepository;

    public DeleteTempTrainUseCase(ITempTrainRepository tempTrainRepository)
    {
        _tempTrainRepository = tempTrainRepository;
    }

    public async Task ExecuteAsync(TempTrainEntity tempTrainEntity)
    {
        await _tempTrainRepository.DeleteAsync(tempTrainEntity);
    }
}
using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.TempTrain;

public class CreateTempTrainUseCase : ICreateTempTrainUseCase
{
    private readonly ITempTrainRepository _tempTrainRepository;

    public CreateTempTrainUseCase(ITempTrainRepository tempTrainRepository)
    {
        _tempTrainRepository = tempTrainRepository;
    }

    public async Task<TempTrainEntity?> ExecuteAsync(Direction originalDirection, Direction tempDirection,
        string technicalKey,
        int externaljourneyId)
    {
        var newTempTrain = new TempTrainEntity
        {
            OriginalDirection = originalDirection,
            TempDirection = tempDirection,
            TechnicalKey = technicalKey,
            ExternalJourneyId = externaljourneyId
        };

        return await _tempTrainRepository.AddAsync(newTempTrain);
    }
}
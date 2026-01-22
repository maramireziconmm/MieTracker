using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CheckIfTrainHasTravellersUseCase : ICheckIfTrainHasTravellersUseCase
{
    public Task<bool> ExecuteAsync(TrainEntity train)
    {
        return Task.FromResult(!train.TechnicalKey.StartsWith('*'));
    }
}
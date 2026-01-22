using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICheckIfTrainHasTravellersUseCase
{
    Task<bool> ExecuteAsync(TrainEntity train);
}
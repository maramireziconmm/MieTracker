using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IGetAllTrainsFromTransitUseCase
{
    Task<List<TrainEntity>> ExecuteAsync();
}
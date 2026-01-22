using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IGetAllTrainsFromMieTrackingUseCase
{
    Task<List<TrainEntity>> ExecuteAsync();
}
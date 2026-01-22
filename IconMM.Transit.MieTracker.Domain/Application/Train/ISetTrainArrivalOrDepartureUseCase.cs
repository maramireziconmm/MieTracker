using IconMM.Transit.MieTracker.Domain.Entities.Mmad;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ISetTrainArrivalOrDepartureUseCase
{
    Task ExecuteAsync(OlCvEntity message);
}
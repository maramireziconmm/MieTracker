using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;

namespace IconMM.Transit.MieTracker.Application.Train;

public class SetTrainArrivalOrDepartureUseCase : ISetTrainArrivalOrDepartureUseCase
{
    public Task ExecuteAsync(OlCvEntity message)
    {
        if (message.Flag)
            //tipo 4 -->  Ocupación, es decir Arrival
            return Task.CompletedTask;

        //tipo 5 --> Liberación, es decir Departure
        return Task.CompletedTask;
    }
}
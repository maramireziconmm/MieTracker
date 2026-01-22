using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IGetAllJourneyFromTransitUseCase
{
    Task<List<JourneyEntity>> ExecuteAsync();
}
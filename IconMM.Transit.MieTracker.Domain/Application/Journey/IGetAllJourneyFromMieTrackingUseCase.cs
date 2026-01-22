using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IGetAllJourneyFromMieTrackingUseCase
{
    Task<List<JourneyEntity>> ExecuteAsync();
}
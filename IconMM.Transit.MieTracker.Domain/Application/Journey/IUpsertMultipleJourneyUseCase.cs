using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IUpsertMultipleJourneyUseCase
{
    Task<List<JourneyEntity>> ExecuteAsync(List<JourneyEntity> entities);
}
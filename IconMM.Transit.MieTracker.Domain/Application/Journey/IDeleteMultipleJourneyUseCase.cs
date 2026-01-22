using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IDeleteMultipleJourneyUseCase
{
    Task<bool> ExecuteAsync(List<JourneyEntity> entities);
}
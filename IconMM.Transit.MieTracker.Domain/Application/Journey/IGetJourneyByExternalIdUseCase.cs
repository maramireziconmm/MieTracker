using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Journey;

public interface IGetJourneyByExternalIdUseCase
{
    Task<JourneyEntity?> ExecuteAsync(int externalId);
}
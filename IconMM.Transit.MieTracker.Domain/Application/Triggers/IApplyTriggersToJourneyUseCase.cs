using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Triggers;

public interface IApplyTriggersToJourneyUseCase
{
    Task ExecuteAsync(TrainEntity train, Dictionary<TrainRouteEntity, List<TriggerEntity>> routeToTriggers,
        DateTime now, List<JourneyRouteEntity> journeyRoutes);
}
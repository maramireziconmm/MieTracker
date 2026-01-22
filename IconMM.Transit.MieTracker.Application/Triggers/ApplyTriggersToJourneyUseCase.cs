using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class ApplyTriggersToJourneyUseCase : IApplyTriggersToJourneyUseCase
{
    private readonly ILogger<ApplyTriggersToJourneyUseCase> _logger;
    private readonly IUpsertMultipleTrainRouteUseCase _updateTrainRouteUseCase;

    public ApplyTriggersToJourneyUseCase(ILogger<ApplyTriggersToJourneyUseCase> logger,
        IUpsertMultipleTrainRouteUseCase updateTrainRouteUseCase)
    {
        _logger = logger;
        _updateTrainRouteUseCase = updateTrainRouteUseCase;
    }

    public async Task ExecuteAsync(TrainEntity train, Dictionary<TrainRouteEntity, List<TriggerEntity>> routeToTriggers,
        DateTime now, List<JourneyRouteEntity> journeyRoutes)
    {
        //recorremos el diccionario de triggers por paradas
        foreach (var kvp in routeToTriggers)
        {
            var trainRoute = kvp.Key;
            var triggers = kvp.Value;
            _logger.LogDebug(
                "Recorriendo el diccionario de triggers por paradas, vamos por la parada {Cp} con orden {Order}",
                trainRoute.ExternalControlPointId,
                trainRoute.Order);
            //buscamos la parada en el viaje
            var stop = journeyRoutes.FirstOrDefault(r => r.Order == trainRoute.Order);
            if (stop is null)
            {
                _logger.LogWarning("Stop not found for control point {TrainRouteId}",
                    trainRoute.ExternalControlPointId);
                return;
            }

            _logger.LogDebug("Stop found for control point {TrainRouteId} con orden {Order}",
                trainRoute.ExternalControlPointId, trainRoute.Order);
            var timeWithOffset = now.AddSeconds(stop.RegulationOffset);


            //recorremos los triggers de la parada
            foreach (var trigger in triggers)
            {
                _logger.LogDebug("Trigger found for control point {TrainRouteId}",
                    trigger.ControlPointNemonicDestination);
                //dependiendo del nemonico del evento, actualizamos la parada
                switch (trigger.EventToGenerateNemonic.FirstOrDefault())
                {
                    case 'E':
                        var timediffE = timeWithOffset - trainRoute.CurrentArrival;
                        trainRoute.CurrentArrival = trainRoute.CurrentArrival.AddSeconds(timediffE.TotalSeconds);
                        trainRoute.HasEntered = true;
                        await _updateTrainRouteUseCase.ExecuteAsync([trainRoute]);
                        break;

                    case 'S':
                        var timediffS = timeWithOffset - trainRoute.CurrentDeparture;
                        trainRoute.HasExited = true;
                        trainRoute.CurrentDeparture =
                            trainRoute.CurrentDeparture.AddSeconds(timediffS.TotalSeconds);
                        await _updateTrainRouteUseCase.ExecuteAsync([trainRoute]);
                        break;
                }

                _logger.LogDebug("Trigger {Trigger} executed in control point {ControlPointId}",
                    trigger.EventToGenerateNemonic, trigger.ControlPointNemonicDestination);
            }
        }
    }
}
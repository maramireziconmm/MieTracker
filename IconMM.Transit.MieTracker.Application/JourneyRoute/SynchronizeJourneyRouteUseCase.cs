using IconMM.Transit.MieTracker.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class SynchronizeJourneyRouteUseCase : ISynchronizeJourneyRouteUseCase
{
    private readonly IDeleteMultipleJourneyRouteUseCase _deleteMultipleJourneyRouteUseCase;
    private readonly IGetAllJourneyRoutesFromMieTrackingUseCase _getAllJourneyRoutesFromMieTrackingUseCase;
    private readonly IGetAllJourneyRoutesFromTransitUseCase _getAllJourneyRoutesFromTransitUseCase;
    private readonly ILogger<SynchronizeControlPointsUseCase> _logger;
    private readonly IUpsertMultipleJourneyRouteUseCase _upsertMultipleJourneyRouteUseCase;

    public SynchronizeJourneyRouteUseCase(
        IGetAllJourneyRoutesFromMieTrackingUseCase getAllJourneyRoutesFromMieTrackingUseCase,
        IGetAllJourneyRoutesFromTransitUseCase getAllJourneyRoutesFromTransitUseCase,
        IDeleteMultipleJourneyRouteUseCase deleteMultipleJourneyRouteUseCase,
        IUpsertMultipleJourneyRouteUseCase upsertMultipleJourneyRouteUseCase,
        ILogger<SynchronizeControlPointsUseCase> logger)
    {
        _getAllJourneyRoutesFromMieTrackingUseCase = getAllJourneyRoutesFromMieTrackingUseCase;
        _getAllJourneyRoutesFromTransitUseCase = getAllJourneyRoutesFromTransitUseCase;
        _deleteMultipleJourneyRouteUseCase = deleteMultipleJourneyRouteUseCase;
        _upsertMultipleJourneyRouteUseCase = upsertMultipleJourneyRouteUseCase;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Journey Routes synchronization started");

        // Obtenemos los trayectos recorridos de mongo
        var mieTrackingJourneyEntities = await _getAllJourneyRoutesFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos los trayectos recorridos de transit
        var transitJourneyEntities = await _getAllJourneyRoutesFromTransitUseCase.ExecuteAsync();

        // Journeys que hay que crear (Están en TransIt pero no en MongoDb) 
        var journeyRoutesToCreate = transitJourneyEntities
            .Where(x => mieTrackingJourneyEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Journeys que hay que actualizar (EStán en TransIt y MongoDb)
        var journeyRoutesToUpdate = transitJourneyEntities
            .Where(x => mieTrackingJourneyEntities
                .Any(y =>
                {
                    if (y.ExternalId != x.ExternalId) return false;
                    if (y.GetHashCode() == x.GetHashCode()) return false;

                    x.Id = y.Id;
                    return true;
                })
            )
            .ToList();

        var journeyRoutesToDelete = mieTrackingJourneyEntities
            .Where(x => transitJourneyEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Merge de las listas de crear y actualizar ya que hacemos upsert
        journeyRoutesToCreate.AddRange(journeyRoutesToUpdate);

        if (journeyRoutesToCreate.Any()) await _upsertMultipleJourneyRouteUseCase.ExecuteAsync(journeyRoutesToCreate);
        if (journeyRoutesToDelete.Any()) await _deleteMultipleJourneyRouteUseCase.ExecuteAsync(journeyRoutesToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            journeyRoutesToCreate.Count - journeyRoutesToUpdate.Count, journeyRoutesToUpdate.Count,
            journeyRoutesToDelete.Count);
    }
}
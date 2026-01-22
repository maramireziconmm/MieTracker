using IconMM.Transit.MieTracker.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class SynchronizeJourneyUseCase : ISynchronizeJourneyUseCase
{
    private readonly IDeleteMultipleJourneyUseCase _deleteMultipleJourneyUseCase;
    private readonly IGetAllJourneyFromMieTrackingUseCase _getAllJourneyFromMieTrackingUseCase;
    private readonly IGetAllJourneyFromTransitUseCase _getAllJourneyFromTransitUseCase;
    private readonly ILogger<SynchronizeControlPointsUseCase> _logger;
    private readonly IUpsertMultipleJourneyUseCase _upsertMultipleJourneyUseCase;

    public SynchronizeJourneyUseCase(IGetAllJourneyFromMieTrackingUseCase getAllJourneyFromMieTrackingUseCase,
        IGetAllJourneyFromTransitUseCase getAllJourneyFromTransitUseCase,
        IDeleteMultipleJourneyUseCase deleteMultipleJourneyUseCase,
        IUpsertMultipleJourneyUseCase upsertMultipleJourneyUseCase,
        ILogger<SynchronizeControlPointsUseCase> logger)
    {
        _getAllJourneyFromMieTrackingUseCase = getAllJourneyFromMieTrackingUseCase;
        _getAllJourneyFromTransitUseCase = getAllJourneyFromTransitUseCase;
        _deleteMultipleJourneyUseCase = deleteMultipleJourneyUseCase;
        _upsertMultipleJourneyUseCase = upsertMultipleJourneyUseCase;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Journey synchronization started");

        // Obtenemos los trayectos de mongo
        var mieTrackingJourneyEntities = await _getAllJourneyFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos los trayectos de transit
        var transitJourneyEntities = await _getAllJourneyFromTransitUseCase.ExecuteAsync();

        // Journeys que hay que crear (Están en TransIt pero no en MongoDb) 
        var journeysToCreate = transitJourneyEntities
            .Where(x => mieTrackingJourneyEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Journeys que hay que actualizar (EStán en TransIt y MongoDb)
        var journeysToUpdate = transitJourneyEntities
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

        var journeysToDelete = mieTrackingJourneyEntities
            .Where(x => transitJourneyEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Merge de las listas de crear y actualizar ya que hacemos upsert
        journeysToCreate.AddRange(journeysToUpdate);

        if (journeysToCreate.Any()) await _upsertMultipleJourneyUseCase.ExecuteAsync(journeysToCreate);
        if (journeysToDelete.Any()) await _deleteMultipleJourneyUseCase.ExecuteAsync(journeysToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            journeysToCreate.Count - journeysToUpdate.Count, journeysToUpdate.Count,
            journeysToDelete.Count);
    }
}
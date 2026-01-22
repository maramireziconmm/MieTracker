using IconMM.Transit.MieTracker.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Track;

public class SynchronizeTracksUseCase : ISynchronizeTracksUseCase
{
    private readonly IDeleteMultipleTrackUseCase _deleteMultipleTrackUseCase;
    private readonly IGetAllTracksFromMieTrackingUseCase _getAllTracksFromMieTrackingUseCase;
    private readonly IGetAllTracksFromTransitUseCase _getAllTracksFromTransitUseCase;
    private readonly ILogger<SynchronizeControlPointsUseCase> _logger;
    private readonly IUpsertMultipleTrackUseCase _upsertMultipleTrackUseCase;

    public SynchronizeTracksUseCase(IGetAllTracksFromTransitUseCase getAllTracksFromTransitUseCase,
        IGetAllTracksFromMieTrackingUseCase getAllTracksFromMieTrackingUseCase,
        IDeleteMultipleTrackUseCase deleteMultipleTrackUseCase,
        IUpsertMultipleTrackUseCase upsertMultipleTrackUseCase,
        ILogger<SynchronizeControlPointsUseCase> logger)
    {
        _getAllTracksFromTransitUseCase = getAllTracksFromTransitUseCase;
        _getAllTracksFromMieTrackingUseCase = getAllTracksFromMieTrackingUseCase;
        _deleteMultipleTrackUseCase = deleteMultipleTrackUseCase;
        _upsertMultipleTrackUseCase = upsertMultipleTrackUseCase;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Track synchronization started");

        // Obtenemos las vías de mongo
        var mieTrackingTracksEntities = await _getAllTracksFromMieTrackingUseCase.ExecuteAsync();

        // obtenemos las vías de transit
        var transItTracksEntities = await _getAllTracksFromTransitUseCase.ExecuteAsync();

        // Tracks que hay que crear (Están en TransIt pero no en mongo)
        var tracksToCreate = transItTracksEntities
            .Where(x => !mieTrackingTracksEntities.Any(y => y.ExternalId == x.ExternalId))
            .ToList();

        // Tracks que hay que actualziar (Están en ambos sitios pero el hash es distinto)
        var tracksToUpdate = transItTracksEntities
            .Where(x => mieTrackingTracksEntities
                .Any(y =>
                {
                    if (y.ExternalId != x.ExternalId) return false;
                    if (y.GetHashCode() == x.GetHashCode()) return false;

                    x.Id = y.Id;
                    return true;
                })
            )
            .ToList();

        // Tracks que hay que eliminar (Está en mongo pero no en transit)
        var tracksToDelete = mieTrackingTracksEntities
            .Where(x => !transItTracksEntities.Any(y => y.ExternalId == x.ExternalId))
            .ToList();

        // Fusionamos listas ya que hacemos upsert
        tracksToCreate.AddRange(tracksToUpdate);

        if (tracksToCreate.Any()) await _upsertMultipleTrackUseCase.ExecuteAsync(tracksToCreate);
        if (tracksToDelete.Any()) await _deleteMultipleTrackUseCase.ExecuteAsync(tracksToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            tracksToCreate.Count - tracksToUpdate.Count, tracksToUpdate.Count, tracksToDelete.Count);
    }
}
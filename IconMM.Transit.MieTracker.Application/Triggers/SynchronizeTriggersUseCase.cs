using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class SynchronizeTriggersUseCase : ISynchronizeTriggersUseCase
{
    private readonly IDeleteMultipleTriggersUseCase _deleteMultipleTriggersUseCase;
    private readonly IGetAllTriggersFromMieTrackingUseCase _getAllTriggersFromMieTrackingUseCase;
    private readonly IGetAllTriggersFromTransItUseCase _getAllTriggersFromTransItUseCase;
    private readonly ILogger<SynchronizeTriggersUseCase> _logger;
    private readonly IUpsertMultipleTriggersUseCase _upsertMultipleTriggersUseCase;

    public SynchronizeTriggersUseCase(IGetAllTriggersFromMieTrackingUseCase getAllTriggersFromMieTrackingUseCase,
        IGetAllTriggersFromTransItUseCase getAllTriggersFromTransItUseCase,
        IUpsertMultipleTriggersUseCase upsertMultipleTriggersUseCase,
        IDeleteMultipleTriggersUseCase deleteMultipleTriggersUseCase,
        ILogger<SynchronizeTriggersUseCase> logger)
    {
        _getAllTriggersFromMieTrackingUseCase = getAllTriggersFromMieTrackingUseCase;
        _getAllTriggersFromTransItUseCase = getAllTriggersFromTransItUseCase;
        _upsertMultipleTriggersUseCase = upsertMultipleTriggersUseCase;
        _deleteMultipleTriggersUseCase = deleteMultipleTriggersUseCase;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Triggers upsert started");

        // Obtenemos triggers de mongo
        var mieTrackingTiggers = await _getAllTriggersFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos triggers de transit
        var transItTriggers = await _getAllTriggersFromTransItUseCase.ExecuteAsync();

        // Triggers a crear (El trigger está en TransIt pero no en mongo)
        var triggersToCreate = transItTriggers
            .Where(x => !mieTrackingTiggers
                .Any(y =>
                    y.ExternalSystemId == x.ExternalSystemId &&
                    y.TrackDeno == x.TrackDeno &&
                    y.ExternalSystemEventType == x.ExternalSystemEventType &&
                    y.ServerDeno == x.ServerDeno &&
                    y.ServerNemonic == x.ServerNemonic &&
                    y.ControlPointNemonicDestination == x.ControlPointNemonicDestination &&
                    y.ControlPointIdDestination == x.ControlPointIdDestination &&
                    y.Direction == x.Direction &&
                    y.EventToGenerateNemonic == x.EventToGenerateNemonic
                )
            )
            .ToList();

        // Triggers a actualizar (El trigger está en ambas colecciones)
        var triggersToUpdate = transItTriggers
            .Where(x => mieTrackingTiggers
                .Any(y =>
                    y.ExternalSystemId == x.ExternalSystemId &&
                    y.TrackDeno == x.TrackDeno &&
                    y.ExternalSystemEventType == x.ExternalSystemEventType &&
                    y.ServerDeno == x.ServerDeno &&
                    y.ServerNemonic == x.ServerNemonic &&
                    y.ControlPointNemonicDestination == x.ControlPointNemonicDestination &&
                    y.ControlPointIdDestination == x.ControlPointIdDestination &&
                    y.Direction == x.Direction &&
                    y.EventToGenerateNemonic == x.EventToGenerateNemonic &&
                    y.GenerateHash() != x.GenerateHash()
                )
            )
            .ToList();

        // Triggers a eliminar (El trigger está en Mongo pero no en TransIT)
        var triggersToDelete = mieTrackingTiggers
            .Where(x => !transItTriggers
                .Any(y =>
                    y.ExternalSystemId == x.ExternalSystemId &&
                    y.TrackDeno == x.TrackDeno &&
                    y.ExternalSystemEventType == x.ExternalSystemEventType &&
                    y.ServerDeno == x.ServerDeno &&
                    y.ServerNemonic == x.ServerNemonic &&
                    y.ControlPointNemonicDestination == x.ControlPointNemonicDestination &&
                    y.ControlPointIdDestination == x.ControlPointIdDestination &&
                    y.Direction == x.Direction &&
                    y.EventToGenerateNemonic == x.EventToGenerateNemonic
                )
            )
            .ToList();

        // Fusionamos listas de creación y actualización ya que hacemos upsert
        triggersToCreate.AddRange(triggersToUpdate);

        if (triggersToCreate.Any()) await _upsertMultipleTriggersUseCase.ExecuteAsync(triggersToCreate);
        if (triggersToDelete.Any()) await _deleteMultipleTriggersUseCase.ExecuteAsync(triggersToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            triggersToCreate.Count - triggersToUpdate.Count, triggersToUpdate.Count,
            triggersToDelete.Count);
    }
}
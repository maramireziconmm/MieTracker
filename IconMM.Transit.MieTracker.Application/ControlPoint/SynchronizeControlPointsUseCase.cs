using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class SynchronizeControlPointsUseCase : ISynchronizeControlPointsUseCase
{
    private readonly IDeleteMultipleControlPointsUseCase _deleteMultipleControlPointsUseCase;
    private readonly IGetAllAlternateControlPointNemonicUseCase _getAllAlternateControlPointNemonicUseCase;
    private readonly IGetAllControlPointsFromMieTrackingUseCase _getAllControlPointsFromMieTrackingUseCase;
    private readonly IGetAllControlPointsFromTransitUseCase _getAllControlPointsFromTransitUseCase;
    private readonly ILogger<SynchronizeControlPointsUseCase> _logger;
    private readonly IUpsertMultipleControlPointUseCase _upsertMultipleControlPointUseCase;

    public SynchronizeControlPointsUseCase(
        IGetAllControlPointsFromMieTrackingUseCase getAllControlPointsFromMieTrackingUseCase,
        IGetAllControlPointsFromTransitUseCase getAllControlPointsFromTransitUseCase,
        IUpsertMultipleControlPointUseCase upsertMultipleControlPointUseCase,
        IDeleteMultipleControlPointsUseCase deleteMultipleControlPointsUseCase,
        ILogger<SynchronizeControlPointsUseCase> logger,
        IGetAllAlternateControlPointNemonicUseCase getAllAlternateControlPointNemonicUseCase)
    {
        _getAllControlPointsFromMieTrackingUseCase = getAllControlPointsFromMieTrackingUseCase;
        _getAllControlPointsFromTransitUseCase = getAllControlPointsFromTransitUseCase;
        _upsertMultipleControlPointUseCase = upsertMultipleControlPointUseCase;
        _deleteMultipleControlPointsUseCase = deleteMultipleControlPointsUseCase;
        _logger = logger;
        _getAllAlternateControlPointNemonicUseCase = getAllAlternateControlPointNemonicUseCase;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("ControlPoints synchronization started");

        // Obtenemos los puntos de control de Mongo
        var mieTrackingControlPointEntities = await _getAllControlPointsFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos los puntos de control de TransIt
        var transitControlPointEntities = await _getAllControlPointsFromTransitUseCase.ExecuteAsync();

        // Obtenemos los nemónicos alternativos de puntos de control de TransIt
        var alternateNemonics = _getAllAlternateControlPointNemonicUseCase.ExecuteAsync();

        // Asignamos los nemónicos alternativos a los puntos de control de TransIt
        await foreach (var alternateNemonic in alternateNemonics)
        {
            var controlPoint = transitControlPointEntities
                .Find(x => x.ExternalId == alternateNemonic.ControlPointId);
            if (controlPoint is null) continue;

            controlPoint.MieNemonicsExternalSystem = alternateNemonic.Nemonics;
        }

        // Puntos de control que hay que crear (Están en Transit pero no en Mongo)
        var controlPointsToCreate = transitControlPointEntities
            .Where(x => mieTrackingControlPointEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Puntos de control que hay que actualizar (Están en ambos sitios)
        var controlPointsToUpdate = transitControlPointEntities
            .Where(x => mieTrackingControlPointEntities
                .Any(y =>
                {
                    if (y.ExternalId != x.ExternalId) return false;
                    if (ExtendedCrypto.GetHashSha256(CleanControlPointToCompare(y)) ==
                        ExtendedCrypto.GetHashSha256(CleanControlPointToCompare(x))) return false;

                    x.Id = y.Id;
                    return true;
                })
            )
            .ToList();

        // Puntos de control que hay que eliminar (Están en Mongo pero no en TransIt)
        var controlPointsToDelete = mieTrackingControlPointEntities
            .Where(x => transitControlPointEntities.All(y => y.ExternalId != x.ExternalId))
            .ToList();

        // Fusionamos listas de crear y actualizar ya que realizamos un Upsert
        controlPointsToCreate.AddRange(controlPointsToUpdate);

        if (controlPointsToCreate.Any()) await _upsertMultipleControlPointUseCase.ExecuteAsync(controlPointsToCreate);
        if (controlPointsToDelete.Any()) await _deleteMultipleControlPointsUseCase.ExecuteAsync(controlPointsToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            controlPointsToCreate.Count - controlPointsToUpdate.Count, controlPointsToUpdate.Count,
            controlPointsToDelete.Count);
    }

    private static string CleanControlPointToCompare(ControlPointEntity entity)
    {
        return
            $"{entity.ExternalId};{entity.Denomination};{entity.Nemonic};{entity.MieNemonic};{string.Join(",", entity.MieNemonicsExternalSystem)}";
    }
}
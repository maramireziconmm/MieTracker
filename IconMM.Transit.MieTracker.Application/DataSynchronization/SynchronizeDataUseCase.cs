using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.DataSynchronization;

public class SynchronizeDataUseCase : ISynchronizeDataUseCase
{
    // Tablas afectadas para ejecutar cada actualización
    private static readonly string[] MiesTables =
    [
        "sistemas_externos", "sistemas_externos_conector", "sistemas_externos_conector_parametros",
        "sistemas_externos_protocolo", "sistemas_externos_tipos", "settings"
    ];

    private static readonly string[] TriggersTables =
    [
        "sistemas_externos", "sistemas_externos_elementos", "sistemas_externos_tipos_eventos", "puntos_control",
        "sistemas_externos_accion_sentidos", "grupos_eventos"
    ];

    private static readonly string[] ControlPointsTables =
    [
        "puntos_control", "sistemas_externos_puntos_control_nemonicos"
    ];

    private static readonly string[] JourneysTables =
    [
        "trayectos"
    ];

    private static readonly string[] JourneyRoutesTables =
    [
        "trayectos_recorrido"
    ];

    private static readonly string[] TrackTables =
    [
        "sistemas_externos_elementos"
    ];

    private static readonly string[] TrainsTables =
    [
        "servicios"
    ];

    private static readonly string[] TrainRoutesTables =
    [
        "servicios_recorrido"
    ];

    private readonly IGetTableSyncStatusToSynchronizeUseCase _getTableSyncStatusToSynchronizeUseCase;
    private readonly ILogger<SynchronizeDataUseCase> _logger;
    private readonly ISynchronizeControlPointsUseCase _synchronizeControlPointsUseCase;
    private readonly ISynchronizeJourneyRouteUseCase _synchronizeJourneyRouteUseCase;
    private readonly ISynchronizeJourneyUseCase _synchronizeJourneyUseCase;
    private readonly ISynchronizeMiesUseCase _synchronizeMiesUseCase;
    private readonly ISynchronizeTracksUseCase _synchronizeTracksUseCase;
    private readonly ISynchronizeTrainRoutesUseCase _synchronizeTrainRoutesUseCase;
    private readonly ISynchronizeTrainsUseCase _synchronizeTrainsUseCase;
    private readonly ISynchronizeTriggersUseCase _synchronizeTriggersUseCase;
    private readonly IUpsertMultipleTableSyncStatusUseCase _upsertMultipleTableSyncStatusUseCase;


    public SynchronizeDataUseCase(IGetTableSyncStatusToSynchronizeUseCase getTableSyncStatusToSynchronizeUseCase,
        ISynchronizeTriggersUseCase synchronizeTriggersUseCase,
        ISynchronizeControlPointsUseCase synchronizeControlPointsUseCase,
        ISynchronizeMiesUseCase synchronizeMiesUseCase,
        ILogger<SynchronizeDataUseCase> logger,
        ISynchronizeJourneyUseCase synchronizeJourneyUseCase,
        IUpsertMultipleTableSyncStatusUseCase upsertMultipleTableSyncStatusUseCase,
        ISynchronizeJourneyRouteUseCase synchronizeJourneyRouteUseCase,
        ISynchronizeTracksUseCase synchronizeTracksUseCase,
        ISynchronizeTrainRoutesUseCase synchronizeTrainRoutesUseCase,
        ISynchronizeTrainsUseCase synchronizeTrainsUseCase)
    {
        _getTableSyncStatusToSynchronizeUseCase = getTableSyncStatusToSynchronizeUseCase;
        _synchronizeTriggersUseCase = synchronizeTriggersUseCase;
        _synchronizeControlPointsUseCase = synchronizeControlPointsUseCase;
        _synchronizeMiesUseCase = synchronizeMiesUseCase;
        _logger = logger;
        _synchronizeJourneyUseCase = synchronizeJourneyUseCase;
        _upsertMultipleTableSyncStatusUseCase = upsertMultipleTableSyncStatusUseCase;
        _synchronizeJourneyRouteUseCase = synchronizeJourneyRouteUseCase;
        _synchronizeTracksUseCase = synchronizeTracksUseCase;
        _synchronizeTrainRoutesUseCase = synchronizeTrainRoutesUseCase;
        _synchronizeTrainsUseCase = synchronizeTrainsUseCase;
    }

    public async Task ExecuteAsync()
    {
        var tableSyncStatusSync = await _getTableSyncStatusToSynchronizeUseCase.ExecuteAsync();

        // Por cada tabla que hay que actualizar realizamos comprobaciones
        // Mies
        var mieTables = tableSyncStatusSync
            .Where(x => MiesTables.Contains(x.TableName))
            .ToList();

        if (mieTables.Any())
        {
            await _synchronizeMiesUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(mieTables);
        }


        //Triggers 
        var triggerTables = tableSyncStatusSync
            .Where(x => TriggersTables.Contains(x.TableName))
            .ToList();

        if (triggerTables.Any())
        {
            await _synchronizeTriggersUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(triggerTables);
        }

        // Control points
        var controlPointTables = tableSyncStatusSync
            .Where(x => ControlPointsTables.Contains(x.TableName))
            .ToList();

        if (controlPointTables.Any())
        {
            await _synchronizeControlPointsUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(controlPointTables);
        }

        //Journeys
        var journeyTables = tableSyncStatusSync
            .Where(x => JourneysTables.Contains(x.TableName))
            .ToList();

        if (journeyTables.Any())
        {
            await _synchronizeJourneyUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(journeyTables);
        }

        // Journey Routes
        var journeyRouteTables = tableSyncStatusSync
            .Where(x => JourneyRoutesTables.Contains(x.TableName))
            .ToList();

        if (journeyRouteTables.Any())
        {
            await _synchronizeJourneyRouteUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(journeyRouteTables);
        }

        // Tracks
        var trackTables = tableSyncStatusSync
            .Where(x => TrackTables.Contains(x.TableName))
            .ToList();

        if (trackTables.Any())
        {
            await _synchronizeTracksUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(trackTables);
        }

        // Trains
        var trainTables = tableSyncStatusSync
            .Where(x => TrainsTables.Contains(x.TableName))
            .ToList();

        if (trainTables.Any())
        {
            await _synchronizeTrainsUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(trainTables);
        }

        // Train routes
        var trainRouteTables = tableSyncStatusSync
            .Where(x => TrainRoutesTables.Contains(x.TableName))
            .ToList();

        if (trainRouteTables.Any())
        {
            await _synchronizeTrainRoutesUseCase.ExecuteAsync();
            await _upsertMultipleTableSyncStatusUseCase.ExecuteAsync(trainRouteTables);
        }

        _logger.LogInformation("Synchronize data finished");
    }
}
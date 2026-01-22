using IconMM.Transit.MieTracker.Domain.Application.MieMessage;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.MieMessage;

public class CalculateMieMessageDelayUseCase : ICalculateMieMessageDelayUseCase
{
    private readonly IControlPointQueryService _controlPointQueryService;
    private readonly ILogger<CalculateMieMessageDelayUseCase> _logger;
    private readonly ITrainQueryService _trainQueryService;
    private readonly ITrainRouteQueryService _trainRouteQueryService;
    private readonly IGetByTechnicalKeyAndControlPointNemonicUseCase _getByTechnicalKeyAndControlPointNemonicUseCase;

    private readonly IGetListByTechnicalKeyAndControlPointNemonicUseCase
        _getListByTechnicalKeyAndControlPointNemonicUseCase;

    public CalculateMieMessageDelayUseCase(ITrainQueryService trainQueryService,
        ITrainRouteQueryService trainRouteQueryService, IControlPointQueryService controlPointQueryService,
        ILogger<CalculateMieMessageDelayUseCase> logger, 
        IGetByTechnicalKeyAndControlPointNemonicUseCase getByTechnicalKeyAndControlPointNemonicUseCase, 
        IGetListByTechnicalKeyAndControlPointNemonicUseCase getListByTechnicalKeyAndControlPointNemonicUseCase)
    {
        _trainQueryService = trainQueryService;
        _trainRouteQueryService = trainRouteQueryService;
        _controlPointQueryService = controlPointQueryService;
        _logger = logger;
        _getByTechnicalKeyAndControlPointNemonicUseCase = getByTechnicalKeyAndControlPointNemonicUseCase;
        _getListByTechnicalKeyAndControlPointNemonicUseCase = getListByTechnicalKeyAndControlPointNemonicUseCase;
    }

    public async Task<List<MieMessageEntity>> ExecuteAsync(MieMessageEntity mieMessageEntity,
        List<TriggerEntity> triggerEntities)
    {
        // Obtenemos la ruta del tren (servicios_recorrido)
        var trainRouteEntities = await _getListByTechnicalKeyAndControlPointNemonicUseCase
            .ExecuteAsync(mieMessageEntity.TrainNumber, mieMessageEntity.StationName, mieMessageEntity.Direction);
        if (trainRouteEntities.Count <= 0)
        {
            _logger.LogError("No train route found for technical key: {TrainNumber}", mieMessageEntity.TrainNumber);
            return [mieMessageEntity];
        }

        var selectedTrainRouteEntities = new Dictionary<int, MieMessageEntity>();

        // Comprobar por cada trigger de retraso si tiene un delay
        foreach (var triggerEntity in triggerEntities.Where(x =>
                     x.EventToGenerateNemonic.ToUpper().FirstOrDefault() == 'R'))
        {
            var cloneMieMessageEntity = mieMessageEntity.DeepClone();

            // Calculamos el delay
            var mieMessageEntityWithDelay = await CaclulateDelayAsync(cloneMieMessageEntity, triggerEntity);
            if (mieMessageEntityWithDelay is null) continue;

            // Hay que coger el orden del recorrido del tren para asignar el delay correcto
            var trainRouteEntity = trainRouteEntities
                .Find(x => x.ExternalControlPointId == triggerEntity.ControlPointIdDestination);
            if (trainRouteEntity is null) continue;

            mieMessageEntityWithDelay.Event = EventType.FRAME_ADIF_MIE_EVENT_CALCULATE_DELAY;
            mieMessageEntityWithDelay.StationName = triggerEntity.ControlPointNemonicDestination;
            mieMessageEntityWithDelay.EventNemonic = triggerEntity.EventToGenerateNemonic;

            selectedTrainRouteEntities.Add(trainRouteEntity.Order, mieMessageEntityWithDelay);
        }

        // Ordenamos por el orden del recorrido del tren y nos quedamos con el primer mensaje
        var finalMieMessageEntity = new List<MieMessageEntity>();
        var orderedSelectedTrainRouteEntity = selectedTrainRouteEntities
            .OrderBy(x => x.Key)
            .Select(x => x.Value)
            .FirstOrDefault();

        if (orderedSelectedTrainRouteEntity is null)
        {
            _logger.LogWarning("No matching train route entity found for any trigger.");
            return [mieMessageEntity];
        }

        // Agregamos a la lista el resto de mensajes que serían: 1 Para el top Master y el resto para cada estación

        var cloneOrderedSelectedTrainRouteEntity = orderedSelectedTrainRouteEntity.DeepClone();
        cloneOrderedSelectedTrainRouteEntity.IsForTopMaster = true;

        finalMieMessageEntity.Add(cloneOrderedSelectedTrainRouteEntity);
        finalMieMessageEntity.AddRange(selectedTrainRouteEntities.Select(x => x.Value));

        return finalMieMessageEntity;
    }

    private async Task<MieMessageEntity?> CaclulateDelayAsync(MieMessageEntity mieMessageEntity,
        TriggerEntity triggerEntity)
    {
        var trainEntity = await _trainQueryService.GetByTechnicalKeyAsync(mieMessageEntity.TrainNumber);
        if (trainEntity is null)
        {
            _logger.LogWarning("Train with technical key {TechnicalKey} not found. Cannot calculate delay.",
                mieMessageEntity.TrainNumber);
            return null;
        }

        var controlPointEntity =
            await _controlPointQueryService.GetByNemonicIdAsync(triggerEntity.ControlPointNemonicDestination);
        if (controlPointEntity is null)
        {
            _logger.LogWarning("Control point with MIE mnemonic {MieNemonic} not found. Cannot calculate delay.",
                mieMessageEntity.StationName);
            return null;
        }

        var trainRouteEntity = await _getByTechnicalKeyAndControlPointNemonicUseCase
            .ExecuteAsync(trainEntity.TechnicalKey, controlPointEntity.MieNemonic, mieMessageEntity.Direction);

        if (trainRouteEntity is null)
        {
            _logger.LogWarning("Train route for train external ID {ExternalTrainId}, technical key {TechnicalKey} " +
                               "and control point {CpName} (external ID: {ExternalControlPointId}) not found. Cannot calculate delay.",
                trainEntity.ExternalId, trainEntity.TechnicalKey, controlPointEntity.Denomination,
                controlPointEntity.ExternalId);
            return null;
        }

        // Calcula el delay en segundos entre la hora teórica de llegada y la actual.
        // Valores positivos: retraso (llegó después).
        // Valores negativos: adelanto (llegó antes).

        long logDelay = 0;
        switch (mieMessageEntity.Direction)
        {
            case Direction.Left:
                mieMessageEntity.DelayIn =
                    (int)Math.Round((mieMessageEntity.Timestamp - trainRouteEntity.TheoreticalArrival).TotalMinutes);
                logDelay = mieMessageEntity.DelayIn;
                break;

            case Direction.Right:
                mieMessageEntity.DelayOut =
                    (int)Math.Round((mieMessageEntity.Timestamp - trainRouteEntity.TheoreticalDeparture).TotalMinutes);
                logDelay = mieMessageEntity.DelayOut;
                break;
        }

        _logger.LogInformation(
            "Delay calculated for train {TrainNumber} at station {StationName}: {DelaySeconds} seconds {Direction} " +
            "(theoretical: {TheoreticalArrival}, actual: {ActualArrival})",
            mieMessageEntity.TrainNumber, controlPointEntity.Denomination, logDelay,
            mieMessageEntity.Direction, trainRouteEntity.TheoreticalArrival, mieMessageEntity.Timestamp);

        return mieMessageEntity;
    }
}
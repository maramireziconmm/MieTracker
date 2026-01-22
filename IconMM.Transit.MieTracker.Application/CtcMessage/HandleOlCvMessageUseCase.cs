using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.CtcMessage;

public class HandleOlCvMessageUseCase : IHandleOlCvMessageUseCase
{
    private readonly IApplyTriggersToJourneyUseCase _applyTriggersToJourneyUseCase;
    private readonly ChannelWriter<TrainEntryEventEntity> _channelWriter;
    private readonly ICheckIfHasTransItTriggersUseCase _checkIfHasTransItTriggersUseCase;
    private readonly ICheckIfTrainExistsUseCase _checkIfTrainExistsUseCase;
    private readonly ICheckIfTrainHasTravellersUseCase _checkIfTrainHasTravellersUseCase;
    private readonly ICheckIfTrainIsInTheLastControlPointUseCase _checkIfTrainIsInTheLastControlPointUseCase;
    private readonly ICheckTrainGarageLockInUseCase _checkTrainGarageLockInUseCase;
    private readonly ICreateTempTrainUseCase _createTempTrainUseCase;
    private readonly ICreateTrainRouteUseCase _createTrainRouteUseCase;
    private readonly ICreateTrainUseCase _createTrainUseCase;
    private readonly IGetAllTrainRouteByTechnicalKeyUseCase _getAllTrainRouteByTechnicalKeyUseCase;
    private readonly IGetIfGotTmpTrainUseCase _getIfGotTmpTrainUseCase;
    private readonly IGetJourneyByLineNemonicUseCase _getJourneyByLineNemonicUseCase;
    private readonly IGetRouteByExternalJourneIdDirUseCase _getRouteByExternalJourneIdDirUseCase;
    private readonly IGetValidTrackByDenoAndDirUseCase _getValidTrackByDenoAndDirUseCase;
    private readonly ILogger<HandleOlCvMessageUseCase> _logger;
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;
    private readonly IPurgeGarageLockInAndTrainUseCase _purgeGarageLockInAndTrainUseCase;
    private readonly IPurgeTrainUseCase _purgeTrainUseCase;

    public HandleOlCvMessageUseCase(
        ICheckIfTrainIsInTheLastControlPointUseCase checkIfTrainIsInTheLastControlPointUseCase,
        ICheckIfTrainExistsUseCase checkIfTrainExistsUseCase,
        IGetValidTrackByDenoAndDirUseCase getValidTrackByDenoAndDirUseCase,
        ILogger<HandleOlCvMessageUseCase> logger,
        ICheckTrainGarageLockInUseCase checkTrainGarageLockInUseCase,
        ICreateTrainUseCase createTrainUseCase,
        ICreateTrainRouteUseCase createTrainRouteUseCase,
        IGetJourneyByLineNemonicUseCase getJourneyByLineNemonicUseCase,
        ICheckIfTrainHasTravellersUseCase checkIfTrainHasTravellersUseCase,
        IGetIfGotTmpTrainUseCase getIfGotTmpTrainUseCase,
        ICheckIfHasTransItTriggersUseCase checkIfHasTransItTriggersUseCase,
        IGetRouteByExternalJourneIdDirUseCase getRouteByExternalJourneIdDirUseCase,
        IGetAllTrainRouteByTechnicalKeyUseCase getAllTrainRouteByTechnicalKeyUseCase,
        IApplyTriggersToJourneyUseCase applyTriggersToJourneyUseCase,
        IPurgeTrainUseCase purgeTrainUseCase,
        IPurgeGarageLockInAndTrainUseCase purgeGarageLockInAndTrainUseCase,
        ICreateTempTrainUseCase createTempTrainUseCase,
        ChannelWriter<TrainEntryEventEntity> channelWriter,
        IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase
    )


    {
        _checkIfTrainIsInTheLastControlPointUseCase = checkIfTrainIsInTheLastControlPointUseCase;
        _checkIfTrainExistsUseCase = checkIfTrainExistsUseCase;
        _getValidTrackByDenoAndDirUseCase = getValidTrackByDenoAndDirUseCase;
        _checkTrainGarageLockInUseCase = checkTrainGarageLockInUseCase;
        _checkIfTrainHasTravellersUseCase = checkIfTrainHasTravellersUseCase;
        _getIfGotTmpTrainUseCase = getIfGotTmpTrainUseCase;
        _checkIfHasTransItTriggersUseCase = checkIfHasTransItTriggersUseCase;
        _getRouteByExternalJourneIdDirUseCase = getRouteByExternalJourneIdDirUseCase;
        _getAllTrainRouteByTechnicalKeyUseCase = getAllTrainRouteByTechnicalKeyUseCase;
        _applyTriggersToJourneyUseCase = applyTriggersToJourneyUseCase;
        _purgeTrainUseCase = purgeTrainUseCase;
        _purgeGarageLockInAndTrainUseCase = purgeGarageLockInAndTrainUseCase;
        _createTempTrainUseCase = createTempTrainUseCase;
        _channelWriter = channelWriter;
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
        _createTrainUseCase = createTrainUseCase;
        _createTrainRouteUseCase = createTrainRouteUseCase;
        _getJourneyByLineNemonicUseCase = getJourneyByLineNemonicUseCase;
        _logger = logger;
    }

    public async Task ExecuteAsync(CtcMessageEntity ctcMessageEntity, MieEntity mieEntity)
    {
        var message = ctcMessageEntity.OlCv;

        //solo para linea 3 temporalmente
        if (message is not { Linea: 3 }) return;

        //obtengo el track si existe por denominacion y direccion
        var track = await _getValidTrackByDenoAndDirUseCase.ExecuteAsync(message.CV, message.Sentido);

        if (track == null)
        {
            _logger.LogWarning("Track with deno {TrackDenomination} and direction {Direction} not found",
                message.CV, message.Sentido);
            return;
        }

        // Extract mieEntity data to publish RabbitMQ message for each actions
        var adapterType =
            Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true,
                out var protocol)
                ? protocol
                : AdapterType.Mqtt;

        var configurationObject = mieEntity.Settings[Setting.ClientConfiguration];

        _logger.LogDebug("Track with deno {TrackDenomination} and direction {Direction} found",
            message.CV, message.Sentido);

        //obtengo el tren si existe 
        var train = await _checkIfTrainExistsUseCase
            .ExecuteAsync(message.Linea.ToString(), message.Sentido,
                message.Tren); //solo comprueba si el tren existe, no el tmp
        var now = DateTime.Now;
        int journeyExternalId;

        if (train == null)
        {
            var journeyEntities = await _getJourneyByLineNemonicUseCase.ExecuteAsync(message.Linea.ToString(),
                message.Sentido switch
                {
                    Direction.Right => JourneyType.Outbound,
                    _ => JourneyType.Inbound
                });


            //en funcion de si es ultima salida o no
            var dir = Direction.Unknown;
            switch (await _checkIfTrainIsInTheLastControlPointUseCase.ExecuteAsync(track, message.Linea.ToString()))
            {
                // Create train in the same direction
                case false:
                {
                    var journeyEntity = journeyEntities?.Find(x => x.JourneyTypeId == track.Direction switch
                    {
                        Direction.Right => JourneyType.Outbound,
                        _ => JourneyType.Inbound
                    });

                    if (journeyEntity == null)
                    {
                        _logger.LogWarning("Journey with nemonic {Nemonic} and dir {Dir} not found",
                            message.Linea, message.Sentido);
                        return;
                    }

                    journeyExternalId = journeyEntity.ExternalId;
                    dir = message.Sentido;
                    break;
                }

                // Create train in reverse direction
                case true:
                {
                    var journeyEntity = journeyEntities?.Find(x => x.JourneyTypeId == track.Direction switch
                    {
                        Direction.Right => JourneyType.Inbound,
                        _ => JourneyType.Outbound
                    });

                    if (journeyEntity == null)
                    {
                        _logger.LogWarning("Journey with nemonic {Nemonic} and dir {Dir} not found",
                            message.Linea, message.Sentido);
                        return;
                    }

                    journeyExternalId = journeyEntity.ExternalId;
                    dir = message.Sentido == Direction.Left ? Direction.Right : Direction.Left;
                    break;
                }
            }

            var newTrainEntity = await _createTrainUseCase.ExecuteAsync(message.Tren, now, dir, journeyExternalId);

            // Send RabbitNotification
            ctcMessageEntity.EventType = EventType.FRAME_CREATE_TRAIN;
            await _messagingPublisherFactoryUseCase.ExecuteAsync(
                JsonConvert.SerializeObject(ctcMessageEntity),
                adapterType,
                configurationObject,
                mieEntity.Id
            );

            if (newTrainEntity != null)
            {
                await _createTrainRouteUseCase
                    .ExecuteAsync(newTrainEntity.MieKey, now, journeyEntities ?? [], dir);

                _logger.LogDebug("Train {TrainName} with {Dir} direction is already created!",
                    newTrainEntity.MieKey, dir);

                train = newTrainEntity;
            }

            //comprobamos si el tren tiene viajeros y ejecutamos los triggers necesarios
            if (train != null) await CheckIfTrainHasTravellersAndTriggersAsync(train, message.Flag, message.CV, now);
        }

        if (train is null) return;

        var tempTrain =
            await _getIfGotTmpTrainUseCase.ExecuteAsync(train.TechnicalKey, train.Direction, train.ExternalJourneyId);
        if (tempTrain != null)
        {
            // borramos all relacionado con el 
            await _purgeTrainUseCase.ExecuteAsync(tempTrain, train);
            ctcMessageEntity.EventType = EventType.FRAME_DELETE_TRAIN;
            await _messagingPublisherFactoryUseCase.ExecuteAsync(
                JsonConvert.SerializeObject(ctcMessageEntity),
                adapterType,
                configurationObject,
                mieEntity.Id
            );
            return;
        }

        var garageLockIn = await _checkTrainGarageLockInUseCase.ExecuteAsync(train);
        if (garageLockIn != null && garageLockIn.TrackDenomination == track.Denomination)
            //borramos su garage lock in y su tren
            await _purgeGarageLockInAndTrainUseCase.ExecuteAsync(garageLockIn, train, track.Denomination);

        var triggersToNemonic = await CheckIfTrainHasTravellersAndTriggersAsync(train, message.Flag, message.CV, now);

        if (triggersToNemonic == null) return;

        if (triggersToNemonic.TryGetValue("E", out var triggers))
        {
            if (triggers.Count == 0) return;

            var laststop =
                await _checkIfTrainIsInTheLastControlPointUseCase.ExecuteAsync(track, message.Linea.ToString());

            if (!laststop)
            {
                var ev = new TrainEntryEventEntity
                {
                    Train = train,
                    Track = track
                };
                await _channelWriter.WriteAsync(ev);
                return;
            }

            var invertedDir = message.Sentido == Direction.Left ? Direction.Right : Direction.Left;

            var reverseTrain = await _checkIfTrainExistsUseCase.ExecuteAsync(message.Linea.ToString(),
                invertedDir, message.Tren);

            var reverseTrainRoute = await _getAllTrainRouteByTechnicalKeyUseCase.ExecuteAsync(message.Tren);

            var temptrain = await _getIfGotTmpTrainUseCase.ExecuteAsync(train.TechnicalKey,
                message.Sentido,
                train.ExternalJourneyId);

            if (temptrain != null)
                _logger.LogDebug(
                    "Temp train {TrainName} with {Dir} temp direction is already created!",
                    temptrain.TechnicalKey, invertedDir);

            if (reverseTrain != null && reverseTrainRoute != null && reverseTrainRoute.Count > 0)
                try
                {
                    var ev = new TrainEntryEventEntity
                    {
                        Train = train,
                        Track = track
                    };
                    await _channelWriter.WriteAsync(ev);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error writing to channel");
                }

            var journeyEntities = await _getJourneyByLineNemonicUseCase.ExecuteAsync(
                message.Linea.ToString(),
                invertedDir switch
                {
                    Direction.Right => JourneyType.Outbound,
                    _ => JourneyType.Inbound
                });

            var journeyEntity = journeyEntities?.Find(x => x.JourneyTypeId == track.Direction switch
            {
                Direction.Right => JourneyType.Inbound,
                _ => JourneyType.Outbound
            });

            if (journeyEntity == null)
            {
                _logger.LogWarning("Journey with nemonic {Nemonic} and dir {Dir} not found",
                    message.Linea, message.Sentido);
                return;
            }

            journeyExternalId = journeyEntity.ExternalId;

            var newReverseTrain =
                await _createTrainUseCase.ExecuteAsync(message.Tren, now, invertedDir, journeyExternalId);
            if (newReverseTrain is null)
            {
                _logger.LogError("Reverse Train not created");
                return;
            }

            var newReverseRoute = await _createTrainRouteUseCase
                .ExecuteAsync(newReverseTrain.TechnicalKey, now, journeyEntities ?? [], invertedDir);
            if (newReverseRoute is null || newReverseRoute.Count == 0)
            {
                _logger.LogDebug("Reverse Route not created");
                return;
            }

            _logger.LogDebug("Reverse route created with {Stops} stops",
                newReverseRoute.Count);
            var newTempTrain = await _createTempTrainUseCase.ExecuteAsync(message.Sentido,
                invertedDir, newReverseTrain.TechnicalKey, journeyExternalId);

            if (newTempTrain is null)
            {
                _logger.LogDebug("Temp train bad created");
                return;
            }

            _logger.LogDebug(
                "Temp train {TrainId} created with {OriginalDirection} original direction and {TempDirection} temp direction",
                newTempTrain.TechnicalKey, newTempTrain.OriginalDirection, newTempTrain.TempDirection);

            //MANAGEDINAMICTRAINDELAY
            var trainEntryEvent = new TrainEntryEventEntity
            {
                Train = train,
                Track = track
            };

            await _channelWriter.WriteAsync(trainEntryEvent);
        }
    }

    private async Task<Dictionary<string, List<TriggerEntity>>?>
        CheckIfTrainHasTravellersAndTriggersAsync(TrainEntity train,
            bool flag,
            string trackDenomination,
            DateTime now)
    {
        if (!await _checkIfTrainHasTravellersUseCase.ExecuteAsync(train))
        {
            _logger.LogDebug("Train {TrainId} has no travellers", train.TechnicalKey);
            //TODO MANAGEDINAMICTRAINDELAY??
            return null;
        }

        _logger.LogDebug("Train {TrainId} has travellers", train.TechnicalKey);

        //cogemos los triggers para el cv y dirección
        var triggerslist = await _checkIfHasTransItTriggersUseCase.ExecuteAsync(trackDenomination,
            train.Direction, flag);
        //si no hay triggers, no hacemos nada
        if (triggerslist.Count == 0)
        {
            _logger.LogDebug("Cv {TrainId} has no triggers", trackDenomination);
            return null;
        }

        _logger.LogDebug("Train {TrainId} has triggers {NumTriggers}",
            train.TechnicalKey, triggerslist.Count);

        //cogemos la ruta del tren por paradas
        var route = await _getAllTrainRouteByTechnicalKeyUseCase.ExecuteAsync(train.MieKey);

        if (route is null || route.Count == 0) return null;

        _logger.LogDebug("Train {TrainId} has  a route with {NumRoutes} stops",
            train.TechnicalKey, route.Count);
        //los agrupamos por control point
        var triggersByCp = triggerslist.ToLookup(t => t.ControlPointIdDestination);

        if (triggersByCp.Count == 0) return null;


        _logger.LogDebug("There {Verb} {Num} {Text} of triggers grouped by control point",
            triggersByCp.Count == 1 ? "is" : "are",
            triggersByCp.Count,
            triggersByCp.Count == 1 ? "group" : "groups");

        //hacemos un diccionario en el que la key es el punto de control y el value es la lista de triggers de ese punto de control
        var routeToTriggers = route
            .Select(r => new { r, list = triggersByCp[r.ExternalControlPointId].ToList() })
            .Where(x => x.list.Count > 0)
            .ToDictionary(x => x.r, x => x.list);

        _logger.LogDebug("Triggers associateds with his control points");


        if (routeToTriggers.Count == 0) return null;
        var journeyRoutes = await _getRouteByExternalJourneIdDirUseCase.ExecuteAsync(train.ExternalJourneyId,
            train.Direction);


        //aplicamos los triggers a la ruta del viaje
        await _applyTriggersToJourneyUseCase.ExecuteAsync(train, routeToTriggers, now, journeyRoutes);

        var triggersToNemonic = triggerslist
            .GroupBy(t => t.EventToGenerateNemonic)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x).ToList()
            );
        return triggersToNemonic;
    }
}
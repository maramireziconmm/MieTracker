using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.MieMessage;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class AdifMieEventLogic : IClientEventLogic
{
    private readonly ICalculateMieMessageDelayUseCase _calculateMieMessageDelayUseCase;
    private readonly IDeleteProcessedFramesUseCase _deleteProcessedFramesUseCase;
    private readonly IGetControlPointByMieNemonicUseCase _getControlPointByMieNemonicUseCase;
    private readonly IGetTriggersByExternalSystemIdUseCase _getTriggersByExternalSystemIdUseCase;
    private readonly ILogger<AdifMieEventLogic> _logger;

    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;
    private readonly ITempTrainQueryService _tempTrainQueryService;
    private readonly ITempTrainRepository _tempTrainRepository;
    private readonly IGetByTechnicalKeyAndControlPointNemonicUseCase _getByTechnicalKeyAndControlPointNemonicUseCase;

    public AdifMieEventLogic(IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase,
        IGetTriggersByExternalSystemIdUseCase getTriggersByExternalSystemIdUseCase,
        IDeleteProcessedFramesUseCase deleteProcessedFramesUseCase,
        ILogger<AdifMieEventLogic> logger,
        ITempTrainQueryService tempTrainQueryService,
        ITempTrainRepository tempTrainRepository,
        ICalculateMieMessageDelayUseCase calculateMieMessageDelayUseCase,
        IGetControlPointByMieNemonicUseCase getControlPointByMieNemonicUseCase,
        IGetByTechnicalKeyAndControlPointNemonicUseCase getByTechnicalKeyAndControlPointNemonicUseCase)
    {
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
        _getTriggersByExternalSystemIdUseCase = getTriggersByExternalSystemIdUseCase;
        _deleteProcessedFramesUseCase = deleteProcessedFramesUseCase;
        _logger = logger;
        _tempTrainQueryService = tempTrainQueryService;
        _tempTrainRepository = tempTrainRepository;
        _calculateMieMessageDelayUseCase = calculateMieMessageDelayUseCase;
        _getControlPointByMieNemonicUseCase = getControlPointByMieNemonicUseCase;
        _getByTechnicalKeyAndControlPointNemonicUseCase = getByTechnicalKeyAndControlPointNemonicUseCase;
    }

    public ClientName ClientName => ClientName.AdifMie;

    /// <summary>
    ///     Procesa el frame recibido (codificado en Base64) construyendo un <see cref="MieMessageEntity" />
    ///     y publicándolo en la plataforma de mensajería configurada para el MIE.
    /// </summary>
    /// <param name="entity">Entidad de frame que contiene el contenido en Base64 a procesar.</param>
    /// <param name="mieEntity">Entidad MIE con la configuración (protocol, configuration) usada para publicar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación.</param>
    /// <returns>Una tarea que completa cuando el mensaje ha sido enviado al publicador de mensajería.</returns>
    public async Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity,
        CancellationToken cancellationToken = default)
    {
        var messageEntity = new MieMessageEntity(Convert.FromBase64String(entity.Content));
        Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true, out var triggerProtocol);
        var configurationObject = mieEntity.Settings[Setting.ClientConfiguration];

        // Comprobamos si el tren está en diario
        var trainRouteEntity = await _getByTechnicalKeyAndControlPointNemonicUseCase
            .ExecuteAsync(messageEntity.TrainNumber, messageEntity.StationName, messageEntity.Direction);

        // Obtener el punto de control a partir del nemónico MIE
        var controlPointEntity = await _getControlPointByMieNemonicUseCase
            .ExecuteAsync(messageEntity.StationName);

        // Si la entidad de punto de control existe, ponemos su nemónico en el mensaje, si no, dejamos el que ya tiene
        messageEntity.StationNemonic = controlPointEntity is not null
            ? controlPointEntity.Nemonic
            : messageEntity.StationNemonic;

        // Flujo para mensajes de ocupación/liberación
        if (messageEntity is
            { Event: EventType.FRAME_ADIF_MIE_TRAIN_OCCUPATION or EventType.FRAME_ADIF_MIE_TRAIN_LIBERATION })
        {
            // Enviar mensaje de ocupación/liberación
            var externalEventTypeMapped = messageEntity.Event switch
            {
                EventType.FRAME_ADIF_MIE_TRAIN_OCCUPATION => ExternalEventType.Ocupacion,
                EventType.FRAME_ADIF_MIE_TRAIN_LIBERATION => ExternalEventType.Liberacion,
                _ => ExternalEventType.Unknown
            };

            // Mapeo de eventos para ocupación/liberación
            messageEntity.EventNemonic = messageEntity.Event switch
            {
                EventType.FRAME_ADIF_MIE_TRAIN_OCCUPATION => "O",
                EventType.FRAME_ADIF_MIE_TRAIN_LIBERATION => "L",
                _ => messageEntity.EventNemonic
            };

            // Si tenemos el punto de control, enviamos el mensaje de Ocupación/Liberación
            if (controlPointEntity is not null)
            {
                // enviar para el TopMaster
                await _messagingPublisherFactoryUseCase.ExecuteAsync(
                    JsonConvert.SerializeObject(messageEntity),
                    triggerProtocol,
                    configurationObject,
                    mieEntity.Id,
                    true
                );

                // para la estación
                await _messagingPublisherFactoryUseCase.ExecuteAsync(
                    JsonConvert.SerializeObject(messageEntity),
                    triggerProtocol,
                    configurationObject,
                    mieEntity.Id
                );
            }

            // Si el tren está en manual, no procesamos más
            if (trainRouteEntity?.ControlType == TrainControlType.Manual)
            {
                _logger.LogInformation("Train {TrainNumber} is under manual control. Skipping MIE event processing.",
                    messageEntity.TrainNumber);

                await _deleteProcessedFramesUseCase.ExecuteAsync(entity);
                return;
            }

            // Buscamos los triggers asociados al sistema externo + dirección + estación + elemento
            var triggers = controlPointEntity is null
                ? []
                : (await _getTriggersByExternalSystemIdUseCase.ExecuteAsync(mieEntity.ExternalControlSystem))
                .Where(x =>
                    messageEntity.Direction == x.Direction &&
                    controlPointEntity.Nemonic == x.ControlPointNemonicDestination &&
                    externalEventTypeMapped == x.ExternalSystemEventType &&
                    messageEntity.Object == x.TrackDeno
                ).ToList();

            _logger.LogInformation(
                "Found {TriggerCount} triggers ({TriggersLetterEvent}) for MIE {MieId}, direction {Dir}, station {Station}, " +
                "event {Event} and track {Track}.",
                triggers.Count, string.Join(',', triggers.Select(x => x.EventToGenerateNemonic)),
                mieEntity.Denomination, messageEntity.Direction, messageEntity.StationName,
                externalEventTypeMapped, messageEntity.Object);

            // Si el tren no está en diario, filtramos los triggers para quedarnos solo con los de tipo "P" (non-stop)
            var nonStopTriggers = triggers
                .Where(x => x.EventToGenerateNemonic.FirstOrDefault() == 'P')
                .ToList();

            /*
             * Si no tenemos tren en el diario (tren NO COMERCIAL) y tenemos triggers de non-stop
             * hay que enviar solo esos triggers.
             */
            if ((trainRouteEntity is null || trainRouteEntity.TrainRouteType == TrainRouteType.NonCommercial) 
                && nonStopTriggers.Count > 0)
            {
                // Establecemos los triggers para enviar solamente los de la 'P'
                triggers = nonStopTriggers;

                _logger.LogInformation(
                    "Train {TrainNumber} not found in diary. Filtering triggers to only include " +
                    "non-stop events. Remaining triggers count: {TriggerCount}.",
                    messageEntity.TrainNumber, triggers.Count);

                // Buscamos el tren temporal para obtener su vía, si es que ha llegado el mensaje de proyección 
                var tempTrainEntity = await _tempTrainQueryService
                    .GetByTechnicalKeyAndControlPointMieNemonicAsync(messageEntity.TrainNumber,
                        messageEntity.StationName);

                // Si existe el tren temporal, usamos su vía proyectada para enviar
                if (tempTrainEntity is not null)
                {
                    messageEntity.Object = tempTrainEntity.TrackNemonic;

                    // Si tenemos el tren temporal, lo eliminamos ya que hemos usado su vía proyectada
                    await _tempTrainRepository.DeleteAsync(tempTrainEntity);
                }
            }

            // Filtrar por triggers de retraso
            var delayTriggers = triggers
                .Where(x => x.EventToGenerateNemonic.ToUpper().FirstOrDefault() == 'R')
                .ToList();

            // Filtrar por triggers que no son de retraso
            triggers = triggers
                .Where(x => x.EventToGenerateNemonic.ToUpper().FirstOrDefault() != 'R')
                .ToList();

            // Enviamos mensajes de retraso
            if (delayTriggers.Count > 0)
            {
                foreach (var delayMessages in await _calculateMieMessageDelayUseCase.ExecuteAsync(messageEntity,
                             delayTriggers))
                {
                    await _messagingPublisherFactoryUseCase.ExecuteAsync(
                        JsonConvert.SerializeObject(delayMessages),
                        triggerProtocol,
                        configurationObject,
                        mieEntity.Id,
                        delayMessages.IsForTopMaster
                    );
                }
            }
            
            // Iteramos por los triggers que no son de retraso
            foreach (var trigger in triggers)
            {
                // Establecemos el nombre de estación destino
                messageEntity.StationName = trigger.ControlPointNemonicDestination;

                // Mapeamos el evento según el nemónico del trigger
                messageEntity.Event = trigger.EventToGenerateNemonic.FirstOrDefault() switch
                {
                    'A' => EventType.FRAME_ADIF_MIE_EVENT_APROX,
                    'E' => EventType.FRAME_ADIF_MIE_EVENT_PARKED,
                    'S' => EventType.FRAME_ADIF_MIE_EVENT_INMEDIATE_EXIT,
                    'B' => EventType.FRAME_ADIF_MIE_EVENT_DELETE,
                    'R' => EventType.FRAME_ADIF_MIE_EVENT_CALCULATE_DELAY,
                    'P' => EventType.FRAME_ADIF_MIE_EVENT_NONSTOP,
                    _ => EventType.UNKNOWN
                };

                // Si el evento mapeado no se encuentra ignoramos
                if (messageEntity.Event is EventType.UNKNOWN)
                {
                    _logger.LogWarning("Unknown event type mapping for trigger {TriggerId} with event " +
                                       "nemonic {EventNemonic}. Skipping.",
                        trigger.Id, trigger.EventToGenerateNemonic);
                    continue;
                }

                // Establecemos el nemónico de evento del trigger al mensaje
                messageEntity.EventNemonic = trigger.EventToGenerateNemonic;

                await _messagingPublisherFactoryUseCase.ExecuteAsync(
                    JsonConvert.SerializeObject(messageEntity),
                    triggerProtocol,
                    configurationObject,
                    mieEntity.Id
                );
            }

            return;
        }

        // Mapeo de eventos que no son triggers de TransIT
        messageEntity.EventNemonic = messageEntity.Event switch
        {
            EventType.FRAME_ADIF_MIE_REGISTER_TRAIN => "CTC_CREATE",
            EventType.FRAME_ADIF_MIE_UNREGISTER_TRAIN => "CTC_DELETE",
            EventType.FRAME_ADIF_MIE_EVENT_PLATFORM_CHANGE => "PLATFORM_CHANGE",
            _ => messageEntity.EventNemonic
        };

        /*
         * Si el evento es de cambio de vía y el tren no está en diario o es un tren NO COMERCIAL.
         * Almacenamos el tren temporalmente con la vía proyectada para usarla en futuros eventos.
         */
        if (messageEntity.Event == EventType.FRAME_ADIF_MIE_EVENT_PLATFORM_CHANGE && 
            (trainRouteEntity is null || trainRouteEntity.TrainRouteType == TrainRouteType.NonCommercial))
        {
            // Si no existe el tren temporal lo creamos con la vía proyectada
            var existingTempTrain = await _tempTrainQueryService
                .GetByTechnicalKeyAndControlPointMieNemonicAsync(messageEntity.TrainNumber,
                    messageEntity.StationName);

            if (existingTempTrain is not null)
            {
                _logger.LogInformation("Temporary train for train number {TrainNumber} and control point " +
                                       "nemonic {1} already exists. Skipping creation.",
                    messageEntity.TrainNumber, messageEntity.StationName);
                return;
            }
            
            // Si no existe, lo creamos
            var tempTrainEntity = new TempTrainEntity
            {
                ControlPointMieNemonic = messageEntity.StationName,
                TrackNemonic = messageEntity.Object,
                OriginalDirection = messageEntity.Direction,
                TechnicalKey = messageEntity.TrainNumber
            };

            await _tempTrainRepository.AddAsync(tempTrainEntity);

            _logger.LogInformation("Temporary train for train number {TrainNumber} and control point mie " +
                                   "nemonic {1} not found. Created new temporary train with track {Track}",
                messageEntity.TrainNumber, messageEntity.StationName, messageEntity.Object);
            
            return;
        }

        // Enviamos mensaje normal
        await _messagingPublisherFactoryUseCase.ExecuteAsync(
            JsonConvert.SerializeObject(messageEntity),
            triggerProtocol,
            configurationObject,
            mieEntity.Id
        );
    }
}
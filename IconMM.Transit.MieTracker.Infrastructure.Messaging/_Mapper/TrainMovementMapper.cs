using Artifact.Transit.MieTrackingDomainComponents.Entities.TrainMovement;
using Artifact.Transit.MieTrackingDomainComponents.Enums;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using ControlPointEntity = Artifact.Transit.MieTrackingDomainComponents.Entities.TrainMovement.ControlPointEntity;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging._Mapper;

/// <summary>
///     Helper estático que contiene mapeadores para transformar entidades de dominio
///     relacionadas con movimientos de tren (SIA, MIE/ADIF, MMAD) a objetos Entity
///     usados por la capa de mensajería.
/// </summary>
public static class TrainMovementMapper
{
    /// <summary>
    ///     Código de parada por defecto usado cuando la propiedad <c>Stn</c> de la entidad
    ///     SIA es <c>null</c>. Se usa para garantizar que el <c>ControlPoint.Code</c>
    ///     siempre tenga un valor válido en el Entity resultante.
    /// </summary>
    private const string DefaultStopCode = "17000";

    /// <summary>
    ///     Mapea una <see cref="SiaEntity" /> a <see cref="TrainMovementEntity" />.
    /// </summary>
    /// <param name="entity">Instancia de <see cref="SiaEntity" /> a mapear.</param>
    /// <returns>
    ///     Un <see cref="TrainMovementEntity" /> con los campos mapeados según el valor
    ///     de <c>entity.Event</c>, o <c>null</c> si el evento no está contemplado
    ///     por el mapeador.
    /// </returns>
    /// <remarks>
    ///     - Usa <see cref="DefaultStopCode" /> cuando <c>entity.Stn</c> es <c>null</c>.
    ///     - Se realizan mapeos para los eventos SIA: PREANUNCIO, APROXIMACION, ESTACIONAMIENTO,
    ///     SALIDA, CAMBIO_NUMERO y ANULACION.
    ///     - La función está diseñada como un método de extensión para facilitar su uso
    ///     directo sobre la entidad.
    /// </remarks>
    public static TrainMovementEntity? ToSiaDto(this SiaEntity entity)
    {
        return entity.Event switch
        {
            EventType.FRAME_SIA_PREANUNCIO => new TrainMovementEntity
            {
                ServiceAction = new ServiceActionEntity { Type = ServiceActionType.Active },
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity
                    { Nemonic = NemonicEventSe.Preanuncio.ToString(), Denomination = "PreAnuncioSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.Dir}",
                    Event = new EventEntity
                    {
                        DelayMovement = new DelayMovementEntity { NemonicEvent = "R", TimeToArrival = $"{entity.Eta}" },
                        PlatformChangeMovement = new PlatformChangeMovementEntity { ArrivalPlatform = $"{entity.Via}" },
                        DestinationChangeMovement = new DestinationChangeMovementEntity
                            { Destination = entity.Destination ?? "" }
                    }
                }
            },
            EventType.FRAME_SIA_APROXIMACION => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity
                    { Nemonic = NemonicEventSe.Aproximacion.ToString(), Denomination = "AproximaciónSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.Dir}",
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity { ArrivalPlatform = $"{entity.Via}" },
                        DestinationChangeMovement = new DestinationChangeMovementEntity
                            { Destination = entity.Destination ?? "" }
                    }
                }
            },
            EventType.FRAME_SIA_ESTACIONAMIENTO => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity
                    { Nemonic = NemonicEventSe.Estacionamiento.ToString(), Denomination = "EstacionamientoSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.Dir}",
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity { ArrivalPlatform = $"{entity.Via}" },
                        DestinationChangeMovement = new DestinationChangeMovementEntity
                            { Destination = entity.Destination ?? "" }
                    }
                }
            },
            EventType.FRAME_SIA_SALIDA => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity { Nemonic = NemonicEventSe.Salida.ToString(), Denomination = "SalidaSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.Dir}",
                    Event = new EventEntity
                    {
                        DeleteTren = new DeleteTrenEntity { Diary = "1" }
                    }
                }
            },
            EventType.FRAME_SIA_CAMBIO_NUMERO => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity
                    { Nemonic = NemonicEventSe.CambioNombre.ToString(), Denomination = "CambioNumeraciónSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.Dir}",
                    Event = new EventEntity
                    {
                        NewService = new NewServiceEntity { Code = entity.TnNew ?? "" }
                    }
                }
            },
            EventType.FRAME_SIA_ANULACION => new TrainMovementEntity
            {
                ServiceAction = new ServiceActionEntity { Type = ServiceActionType.Cancel },
                ControlSystem = new ControlSystemEntity { Value = "SIA" },
                EventSe = new EventSeEntity
                    { Nemonic = NemonicEventSe.Anulacion.ToString(), Denomination = "AnulaciónSIA" },
                Service = new ServiceEntity { Code = entity.Tn },
                ControlPoint = new ControlPointEntity { Code = entity.Stn ?? DefaultStopCode }
            },
            _ => null
        };
    }

    /// <summary>
    ///     Mapea una entidad MIE/ADIF (<see cref="MieMessageEntity" />) a
    ///     <see cref="TrainMovementEntity" /> en función del <c>Event</c> recibido.
    /// </summary>
    /// <param name="entity">Instancia de <see cref="MieMessageEntity" /> a mapear.</param>
    /// <returns>
    ///     Un <see cref="TrainMovementEntity" /> con los datos mapeados o <c>null</c>
    ///     si el evento no está soportado por el mapeador.
    /// </returns>
    /// <remarks>
    ///     - Los eventos de registro y anulación de tren están mapeados (REGISTER/UNREGISTER).
    ///     - Hay un caso comentado/pendiente para <c>FRAME_ADIF_MIE_EVENT_APROX</c> donde
    ///     aún falta definir el mapping (véase el TODO en el código).
    /// </remarks>
    public static TrainMovementEntity? ToAdifDto(this MieMessageEntity entity)
    {
        var mieKey = GenerateMieKey(entity.TrainNumber, DateTime.Now);
        var defaultControlSystem = new ControlSystemEntity { Value = "MIE" };
        var defaultService = new ServiceEntity { Code = entity.TrainNumber, CodeMie = mieKey };
        var defaultControlPoint = new ControlPointEntity { Code = entity.StationNemonic };
        var defaultEventSe = new EventSeEntity
        {
            Nemonic = !string.IsNullOrEmpty(entity.EventNemonic) ? entity.EventNemonic : entity.Event.ToString()
        };

        return entity.Event switch
        {
            // PENDIENTE: preguntar a Lale cómo hay que mapear esto
            EventType.FRAME_ADIF_MIE_REGISTER_TRAIN => new TrainMovementEntity
            {
                ControlSystem = defaultControlSystem,
                EventSe = defaultEventSe,
                CtcTrainRegistration = new CtcTrainRegistrationEntity
                {
                    ControlSystem = defaultControlSystem,
                    Service = defaultService,
                    ControlPointEventCvOrigin = defaultControlPoint
                }
            },
            EventType.FRAME_ADIF_MIE_UNREGISTER_TRAIN => new TrainMovementEntity
            {
                ControlSystem = defaultControlSystem,
                EventSe = defaultEventSe,
                CtcTrainUnRegistration = new CtcTrainUnRegistrationEntity
                {
                    Action = "pasar_a_manual",
                    ControlSystem = defaultControlSystem,
                    Service = defaultService,
                    ControlPointEventCvOrigin = defaultControlPoint
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_APROX => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity
                        {
                            ArrivalPlatform = entity.Object
                        }
                    }
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_PARKED => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString()
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_NONSTOP => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity
                        {
                            ArrivalPlatform = entity.Object
                        }
                    }
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_INMEDIATE_EXIT => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString()
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_PLATFORM_CHANGE => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity
                        {
                            ArrivalPlatform = entity.Object
                        }
                    }
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_DELETE => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Event = new EventEntity
                    {
                        DeleteTren = new DeleteTrenEntity
                        {
                            Diary = "1"
                        }
                    }
                }
            },
            EventType.FRAME_ADIF_MIE_EVENT_CALCULATE_DELAY => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Event = new EventEntity
                    {
                        DelayMovement = new DelayMovementEntity
                        {
                            TimeToArrival = entity.DelayIn.ToString(),
                            TimeToDeparture = entity.DelayOut.ToString()
                        }
                    }
                }
            },
            EventType.FRAME_ADIF_MIE_TRAIN_OCCUPATION => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Cv = entity.Object
                }
            },
            EventType.FRAME_ADIF_MIE_TRAIN_LIBERATION => new TrainMovementEntity
            {
                EventSe = defaultEventSe,
                ControlSystem = defaultControlSystem,
                Service = defaultService,
                ControlPoint = defaultControlPoint,
                Movement = new MovementEntity
                {
                    Direction = ((int)entity.Direction).ToString(),
                    Cv = entity.Object
                }
            },
            _ => null
        };
    }

    /// <summary>
    ///     Mapea una <see cref="CtcMessageEntity" /> (MMAD) a <see cref="TrainMovementEntity" />.
    /// </summary>
    /// <param name="entity">Instancia de <see cref="CtcMessageEntity" /> a mapear.</param>
    /// <returns>
    ///     Entity mapeado si el <c>EventType</c> es conocido; de lo contrario <c>null</c>.
    /// </returns>
    /// <remarks>
    ///     - Mapea eventos de creación, borrado, renombrado de tren y algunos casos
    ///     específicos de Metro de Madrid (FRAME_METRO_MADRID_VA).
    ///     - Se preserva la lógica actual; esta función también es un método de extensión
    ///     para uso directo sobre la entidad.
    /// </remarks>
    public static TrainMovementEntity? ToMmadDto(this CtcMessageEntity entity)
    {
        return entity.EventType switch
        {
            EventType.FRAME_CREATE_TRAIN => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "MMAD" },
                EventSe = new EventSeEntity { Nemonic = NemonicEventSe.CtcCreate.ToString() },
                Service = new ServiceEntity { Code = entity.OlCv?.Tren ?? "" },
                Movement = new MovementEntity
                {
                    Direction = entity.OlCv?.Sentido.ToString() ?? "",
                    Line = entity.OlCv?.Linea.ToString() ?? ""
                }
            },
            EventType.FRAME_DELETE_TRAIN => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "MMAD" },
                EventSe = new EventSeEntity { Nemonic = NemonicEventSe.CtcCreate.ToString() },
                Service = new ServiceEntity { Code = entity.OlCv?.Tren ?? "" },
                Movement = new MovementEntity
                {
                    Direction = entity.OlCv?.Sentido.ToString() ?? "",
                    Line = entity.OlCv?.Linea.ToString() ?? "",
                    Event = new EventEntity
                    {
                        DeleteTren = new DeleteTrenEntity { Diary = "0" }
                    }
                }
            },
            EventType.FRAME_RENAME_TRAIN => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "MMAD" },
                EventSe = new EventSeEntity { Nemonic = NemonicEventSe.CheckIn.ToString() },
                Service = new ServiceEntity { Code = entity.OlCv?.Tren ?? "" },
                Movement = new MovementEntity
                {
                    Direction = $"{entity.OlCv?.Sentido}",
                    Line = entity.TrainDescription?.ChangeTrainOrder?.Line.ToString() ?? "",
                    Event = new EventEntity
                    {
                        NewService = new NewServiceEntity
                        {
                            Code = entity.TrainDescription?.ChangeTrainOrder?.ActualTrainNumber ?? ""
                        }
                    }
                }
            },
            EventType.FRAME_METRO_MADRID_VA => new TrainMovementEntity
            {
                ControlSystem = new ControlSystemEntity { Value = "MMAD" },
                EventSe = new EventSeEntity { Nemonic = NemonicEventSe.CheckIn.ToString() },
                // Service = new ServiceEntity { Code = entity.OlCv?.Tren },
                Movement = new MovementEntity
                {
                    // Direction=$"{entity.OlCv?.Sentido}",
                    Line = entity.EstAgrup?.EstElemList[0].Lin.ToString() ?? "",
                    Event = new EventEntity
                    {
                        PlatformChangeMovement = new PlatformChangeMovementEntity
                        {
                            ArrivalPlatform =
                                $"{entity.EstAgrup?.EstElemList[0].Nem ?? ""};{entity.EstAgrup?.EstElemList[0].Elem ?? ""}"
                        }
                    }
                }
            },
            _ => null
        };
    }

    private static string GenerateMieKey(string trainNumber, DateTime date, string company = "1")
    {
        return $"{company}_{trainNumber}_{date.Year - 1900}:{date.Month - 1}:{date.Day}";
    }
}
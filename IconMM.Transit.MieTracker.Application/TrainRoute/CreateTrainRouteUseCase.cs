using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class CreateTrainRouteUseCase : ICreateTrainRouteUseCase
{
    private readonly IGetAllTracksFromMieTrackingUseCase _getAllTracksFromMieTrackingUseCase;

    // private readonly IGetJourneyByExternalIdUseCase _getJourneyByExternalIdUseCase;
    private readonly IGetRouteByExternalJourneIdDirUseCase _getJourneyRouteByExternalJourneyIdDirUseCase;
    private readonly ILogger<CreateTrainRouteUseCase> _logger;
    private readonly ITrainRouteRepository _trainRouteRepository;

    public CreateTrainRouteUseCase( /*IGetJourneyByExternalIdUseCase getJourneyByExternalIdUseCase,*/
        IGetRouteByExternalJourneIdDirUseCase getJourneyRouteByExternalJourneIdDirUseCase,
        ITrainRouteRepository trainRouteRepository,
        IGetAllTracksFromMieTrackingUseCase getAllTracksFromMieTrackingUseCase,
        ILogger<CreateTrainRouteUseCase> logger)
    {
        // _getJourneyByExternalIdUseCase = getJourneyByExternalIdUseCase;
        _getJourneyRouteByExternalJourneyIdDirUseCase = getJourneyRouteByExternalJourneIdDirUseCase;
        _trainRouteRepository = trainRouteRepository;
        _getAllTracksFromMieTrackingUseCase = getAllTracksFromMieTrackingUseCase;
        _logger = logger;
    }

    public async Task<List<TrainRouteEntity>?> ExecuteAsync(string technicalKey, DateTime startAt,
        List<JourneyEntity> journeyEntities, Direction dir)
    {
        // Trayecto actual
        var currentJourneyRoute = journeyEntities.Find(x => x.JourneyTypeId == dir switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        });

        if (currentJourneyRoute is null)
        {
            _logger.LogWarning("Current journey with dir {Dir} not found", dir);
            return null;
        }

        // Obtener rutas del trayecto
        var journeyRouteEntities = await _getJourneyRouteByExternalJourneyIdDirUseCase
            .ExecuteAsync(currentJourneyRoute.ExternalId, dir);

        if (!journeyRouteEntities.Any())
        {
            _logger.LogWarning("Current journey route with journeyExternalId {JourneyExternalId} dir " +
                               "{Dir} not found", currentJourneyRoute.ExternalId, dir);
            return null;
        }

        // TODO: COMENTADO YA QUE HE VISTO EN CODIGO LEGACY QUE SOLAMENTE SE CALCULA PARA LA PRIMERA ESTACIÓN
        //       DEL TRAYECTO.
        // Obtener el trayecto para comprobar el estado del VA
        // var journeyEntity = await _getJourneyByExternalIdUseCase.ExecuteAsync(currentJourneyRoute.ExternalId);

        // Obtener el trayecto reverso para comprobar estado del VA
        var reverseJourneyEntity = journeyEntities.Find(x => x.JourneyTypeId == dir switch
        {
            Direction.Right => JourneyType.Inbound,
            _ => JourneyType.Outbound
        });

        // Obtener las tracks
        var trackEntities = await _getAllTracksFromMieTrackingUseCase.ExecuteAsync();

        TrackType[] vaValidTypes =
        [
            TrackType.VaAnteriorInferior,
            TrackType.VaAnteriorSuperior,
            TrackType.VaPosteriorInferior,
            TrackType.VaPosteriorSuperior
        ];

        // TODO: COMENTADO YA QUE HE VISTO EN CODIGO LEGACY QUE SOLAMENTE SE CALCULA PARA LA PRIMERA ESTACIÓN
        //       DEL TRAYECTO.
        // Obtener el VA actual
        // var vaEntity = trackEntities
        //     .Find(x =>
        //         x.Denomination == journeyEntity?.CurrentVa &&
        //         vaValidTypes.Contains(x.TrackType)
        //     );

        // Obtener el VA del Journey reverso
        var reverseVa = trackEntities
            .Find(x =>
                x.Denomination == reverseJourneyEntity?.CurrentVa &&
                vaValidTypes.Contains(x.TrackType)
            );

        var trainRouteEntitiesToCreate = new List<TrainRouteEntity>();
        var index = 0;
        var lastDepartureTime = DateTime.MinValue;
        foreach (var journeyRouteEntity in journeyRouteEntities)
        {
            /*
             * En función de donde esté activo el VA habrá que obtener la track de la vía 1 o 2.
             * Si tenemos VA realizamos el switch.
             * Si no lo tenemos jugamos con la dirección del tren.
             */

            var trackPosition = dir == Direction.Right ? 1 : 2;
            var tmpDir = dir;

            /*
             * Si el index es 0 (primera estación)
             *  1. Obtener el Journey reverso para ver de donde parte el tren
             *  2. Comprobar si tiene el VA activo o no
             *  3. Si está arriba buscar el CV de la estación de la vía 2
             *  3. Si está abajo buscar el CV de la estación de la vía 1
             */
            if (index == 0)
                switch (dir)
                {
                    case Direction.Right:
                        switch (reverseVa?.TrackType)
                        {
                            // Vía 2
                            case TrackType.VaAnteriorSuperior or TrackType.VaAnteriorInferior:
                                trackPosition = 2;
                                tmpDir = Direction.Left;
                                break;

                            // Vía 1
                            case TrackType.VaPosteriorSuperior or TrackType.VaPosteriorInferior:
                                trackPosition = 1;

                                // Invertimos la dirección de la vía para obtener el CV de la vía 1
                                tmpDir = Direction.Right;
                                break;

                            /*
                             * Si no tiene VA coger por defecto por la dirección del tren. Al ser izquierda necesito
                             * los de la vía 1.
                             */
                            default:
                                trackPosition = 1;
                                break;
                        }

                        break;

                    case Direction.Left:

                        switch (reverseVa?.TrackType)
                        {
                            // Vía 1
                            case TrackType.VaAnteriorSuperior or TrackType.VaAnteriorInferior:
                                trackPosition = 1;

                                // Invertimos la dirección de la vía para obtener el CV de la vía 1
                                tmpDir = Direction.Right;
                                break;

                            // Vía 2
                            case TrackType.VaPosteriorSuperior or TrackType.VaPosteriorInferior:
                                trackPosition = 2;
                                tmpDir = Direction.Left;
                                break;

                            /*
                             * Si no tiene VA coger por defecto por la dirección del tren. Al ser izquierda necesito
                             * los de la vía 2.
                             */
                            default:
                                trackPosition = 2;
                                break;
                        }

                        break;
                }

            // switch (index)
            // {
            //    
            //     case 0:
            //         
            //         
            //         break;
            //
            //     // TODO: COMENTADO YA QUE HE VISTO EN CODIGO LEGACY QUE SOLAMENTE SE CALCULA PARA LA PRIMERA ESTACIÓN
            //     //       DEL TRAYECTO.
            //     /*
            //      * Si el index es el último (última estación)
            //      *  1. Obtener el Journey correcto
            //      *  2. Comprobar si tiene activo el Va o no
            //      *  3. Si está arriba buscar el CV de la estación de la vía 1
            //      *  3. Si está abajo buscar el CV de la estación de la vía 2
            //      */
            //     // case var _ when journeyRouteEntities.Count - 1 == index:
            //     //     trackPosition = vaEntity?.TrackType switch
            //     //     {
            //     //         TrackTypeEnum.VaAnteriorSuperior => 2, // Vía 2
            //     //         TrackTypeEnum.VaPosteriorSuperior => 1, // Vía 1
            //     //         TrackTypeEnum.VaAnteriorInferior => 2, // Vía 2,
            //     //         TrackTypeEnum.VaPosteriorInferior => 2, // Vía 2
            //     //         _ => dir switch
            //     //         {
            //     //             DirectionEnum.Right => 1, // Vía 1
            //     //             _ => 2 // Vía 2
            //     //         }
            //     //     };
            //     //
            //     //     // Invertimos la dirección de la vía si el VA es superior para obtener el CV de la vía 2
            //     //     if (vaEntity is not null && trackPosition == 2)
            //     //         dir = dir == DirectionEnum.Right ? DirectionEnum.Left : DirectionEnum.Right;
            //     //
            //     //     break;
            //
            //     default:
            //         trackPosition = dir switch
            //         {
            //             DirectionEnum.Right => 1, // Vía 1
            //             _ => 2 // Vía 2
            //         };
            //         break;
            // }

            var trackEntityExternalId = trackEntities
                .Find(x => x.Direction == tmpDir &&
                           x.ExternalControlPointId ==
                           journeyRouteEntity.ExternalControlPointId &&
                           x.TrackType == TrackType.CvPuntoControl &&
                           x.TrackPosition == trackPosition)?.ExternalId ?? 0;

            var arrivalTime = index == 0
                ? startAt
                : lastDepartureTime.AddSeconds(journeyRouteEntities[index - 1].TimeNextStop);

            var trainRouteEntity = new TrainRouteEntity
            {
                ExternalControlPointId = journeyRouteEntity.ExternalControlPointId,
                ExternalRouteTypeId = (int)journeyRouteEntity.TourType,
                Order = journeyRouteEntity.Order,
                TechnicalKey = technicalKey,
                // Si es el primer recorrido el tiempo es el que viene, si no el anterior departure +
                // el tiempo a la siguiente estación del anterior registro
                TheoreticalArrival = arrivalTime,
                CurrentArrival = arrivalTime,
                TheoreticalDeparture = arrivalTime.AddSeconds(journeyRouteEntity.TimeStopped),
                CurrentDeparture = arrivalTime.AddSeconds(journeyRouteEntity.TimeStopped),
                ExternalCurrentArrivalTrackId = trackEntityExternalId,
                ExternalTheoreticalArrivalTrackId = trackEntityExternalId,
                ExternalCurrentDepartureTrackId = trackEntityExternalId,
                ExternalTheoreticalDepartureTrackId = trackEntityExternalId,
                TimeStopped = journeyRouteEntity.TimeStopped,
                TimeNextStop = journeyRouteEntity.TimeNextStop,
                HasEntered = false,
                HasExited = false
            };

            trainRouteEntitiesToCreate.Add(trainRouteEntity);

            index++;
            lastDepartureTime = trainRouteEntity.TheoreticalDeparture;
        }

        return await _trainRouteRepository.CreateMultiple(trainRouteEntitiesToCreate);
    }
}
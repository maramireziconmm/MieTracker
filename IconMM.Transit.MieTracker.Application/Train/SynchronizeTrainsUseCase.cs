using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Utils;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class SynchronizeTrainsUseCase : ISynchronizeTrainsUseCase
{
    private readonly IDeleteMultipleTrainUseCase _deleteMultipleTrainUseCase;
    private readonly IGetAllJourneyFromMieTrackingUseCase _getAllJourneyFromMieTrackingUseCase;
    private readonly IGetAllTrainsFromMieTrackingUseCase _getAllTrainsFromMieTrackingUseCase;
    private readonly IGetAllTrainsFromTransitUseCase _getAllTrainsFromTransitUseCase;
    private readonly ILogger<SynchronizeTrainsUseCase> _logger;
    private readonly IUpsertMultipleTrainUseCase _upsertMultipleTrainUseCase;

    public SynchronizeTrainsUseCase(IDeleteMultipleTrainUseCase deleteMultipleTrainUseCase,
        IGetAllTrainsFromMieTrackingUseCase getAllTrainsFromMieTrackingUseCase,
        IGetAllTrainsFromTransitUseCase getAllTrainsFromTransitUseCase,
        IUpsertMultipleTrainUseCase upsertMultipleTrainUseCase,
        ILogger<SynchronizeTrainsUseCase> logger,
        IGetAllJourneyFromMieTrackingUseCase getAllJourneyFromMieTrackingUseCase)
    {
        _deleteMultipleTrainUseCase = deleteMultipleTrainUseCase;
        _getAllTrainsFromMieTrackingUseCase = getAllTrainsFromMieTrackingUseCase;
        _getAllTrainsFromTransitUseCase = getAllTrainsFromTransitUseCase;
        _upsertMultipleTrainUseCase = upsertMultipleTrainUseCase;
        _logger = logger;
        _getAllJourneyFromMieTrackingUseCase = getAllJourneyFromMieTrackingUseCase;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Train synchronization started");

        // Obtenemos los servicios de mongo
        var mieTrackingTrainsEntities = await _getAllTrainsFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos los trayectos
        var mieTrackingJourneyEntities = await _getAllJourneyFromMieTrackingUseCase.ExecuteAsync();

        // Creamos diccionario para datos de Mongo con tupla de Clave tecnica - Sentido - identificador linea
        var mieTrackingTrainsWithJourneyTouple =
            new Dictionary<(string TechnicalKey, Direction Dir, string LineNemonic), TrainEntity>();

        foreach (var trainEntity in mieTrackingTrainsEntities)
        {
            // Buscamos el journey
            var journeyEntity = mieTrackingJourneyEntities
                .FirstOrDefault(x => x.ExternalId == trainEntity.ExternalJourneyId);
            // SAM 2025-11-25: Comentado para permitir servicios sin trayecto
            // if (journeyEntity == null) continue;

            // Agregamos al diccionario
            if (!mieTrackingTrainsWithJourneyTouple.TryAdd(
                    (trainEntity.TechnicalKey, trainEntity.Direction, journeyEntity?.LineNemonic ?? ""), trainEntity))
                mieTrackingTrainsWithJourneyTouple
                    [(trainEntity.TechnicalKey, trainEntity.Direction, journeyEntity?.LineNemonic ?? "")] = trainEntity;
        }

        // obtenemos los servicios  de transit
        var transItTrainsEntities = await _getAllTrainsFromTransitUseCase.ExecuteAsync();

        // Creamos diccionario para datos de TransIt con tupla de Clave tecnica - Sentido - identificador linea
        var transItTrainsWithJourneyTouple =
            new Dictionary<(string TechnicalKey, Direction Dir, string LineNemonic), TrainEntity>();

        foreach (var trainEntity in transItTrainsEntities)
        {
            // Buscamos el journey
            var journeyEntity = mieTrackingJourneyEntities
                .FirstOrDefault(x => x.ExternalId == trainEntity.ExternalJourneyId);
            // SAM 2025-11-25: Comentado para permitir servicios sin trayecto
            // if (journeyEntity == null) continue;

            // Agregamos al diccionario
            if (!transItTrainsWithJourneyTouple.TryAdd(
                    (trainEntity.TechnicalKey, trainEntity.Direction, journeyEntity?.LineNemonic ?? ""), trainEntity))
                transItTrainsWithJourneyTouple
                    [(trainEntity.TechnicalKey, trainEntity.Direction, journeyEntity?.LineNemonic ?? "")] = trainEntity;
        }

        // Servicios recorridos que hay que crear (Están en TransIt pero no en mongo)
        var trainsToCreate = transItTrainsWithJourneyTouple
            .Where(x => mieTrackingTrainsWithJourneyTouple
                .All(y => y.Key != x.Key))
            .Select(x => x.Value)
            .ToList();

        // Servicios recorridos que hay que actualizar (Están en ambos sitios pero el hash es distinto)

        var trainsToUpdate = transItTrainsWithJourneyTouple
            .Where(x => mieTrackingTrainsWithJourneyTouple
                .Any(y =>
                {
                    if (y.Key != x.Key) return false;
                    if (y.Value.GenerateHash() == x.Value.GenerateHash()) return false;

                    x.Value.Id = y.Value.Id;
                    return true;
                })
            )
            .Select(x => x.Value)
            .ToList();

        // Tracks que hay que eliminar (Está en mongo pero no en transit)
        var trainsToDelete = mieTrackingTrainsWithJourneyTouple
            .Where(x => transItTrainsWithJourneyTouple
                .All(y => y.Key != x.Key))
            .Select(x => x.Value)
            .ToList();

        // Fusionamos listas ya que hacemos upsert
        trainsToCreate.AddRange(trainsToUpdate);

        if (trainsToCreate.Any()) await _upsertMultipleTrainUseCase.ExecuteAsync(trainsToCreate);
        if (trainsToDelete.Any()) await _deleteMultipleTrainUseCase.ExecuteAsync(trainsToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            trainsToCreate.Count - trainsToUpdate.Count, trainsToUpdate.Count, trainsToDelete.Count);
    }
}
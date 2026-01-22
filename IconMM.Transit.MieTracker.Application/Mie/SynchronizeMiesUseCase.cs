using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class SynchronizeMiesUseCase : ISynchronizeMiesUseCase
{
    private readonly IDeleteMultipleMiesUseCase _deleteMultipleMiesUseCase;
    private readonly IGetAllMiesFromMieTrackingUseCase _getAllMiesFromMieTrackingUseCase;
    private readonly IGetAllMiesFromTransItUseCase _getAllMiesFromTransItUseCase;
    private readonly ILogger<SynchronizeMiesUseCase> _logger;
    private readonly IUpsertMultipleMieUseCase _upsertMultipleMieUseCase;

    public SynchronizeMiesUseCase(ILogger<SynchronizeMiesUseCase> logger,
        IDeleteMultipleMiesUseCase deleteMultipleMiesUseCase,
        IUpsertMultipleMieUseCase upsertMultipleMieUseCase,
        IGetAllMiesFromTransItUseCase getAllMiesFromTransItUseCase,
        IGetAllMiesFromMieTrackingUseCase getAllMiesFromMieTrackingUseCase)
    {
        _logger = logger;
        _deleteMultipleMiesUseCase = deleteMultipleMiesUseCase;
        _upsertMultipleMieUseCase = upsertMultipleMieUseCase;
        _getAllMiesFromTransItUseCase = getAllMiesFromTransItUseCase;
        _getAllMiesFromMieTrackingUseCase = getAllMiesFromMieTrackingUseCase;
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Mie upsert started");

        // Obtenemos las entidades de MongoDB
        var miesTrackingMies = await _getAllMiesFromMieTrackingUseCase.ExecuteAsync();

        // Obtenemos las entidades desde TransIt
        var transItMies = await _getAllMiesFromTransItUseCase.ExecuteAsync();

        var miesToCreate = transItMies
            .Where(x => miesTrackingMies.All(y => y.Denomination != x.Denomination))
            .ToList();

        var miesToUpdate = transItMies
            .Where(x => miesToCreate
                .Any(y =>
                {
                    if (y.Denomination != x.Denomination) return false;
                    if (y.GetHashCode() == x.GetHashCode()) return false;

                    x.Id = y.Id;
                    return true;
                })
            ).ToList();

        var miesToDelete = miesTrackingMies
            .Where(x => transItMies.All(y => y.Denomination != x.Denomination))
            .ToList();

        // Fusionamos listas de creación y actualización porque hacemos upsert
        miesToCreate.AddRange(miesToUpdate);

        if (miesToCreate.Any()) await _upsertMultipleMieUseCase.ExecuteAsync(miesToCreate);
        if (miesToDelete.Any()) await _deleteMultipleMiesUseCase.ExecuteAsync(miesToDelete);

        _logger.LogInformation("{CountCreated} created | {CountUpdated} updated | {CountDeleted} deleted",
            miesToCreate.Count - miesToUpdate.Count, miesToUpdate.Count,
            miesToDelete.Count);
    }
}
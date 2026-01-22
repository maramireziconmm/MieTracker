using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CreateTrainUseCase : ICreateTrainUseCase
{
    private readonly IGetJourneyByExternalIdUseCase _getJourneyByExternalIdUseCase;
    private readonly IGetRouteByExternalJourneIdDirUseCase _getRouteByExternalJourneIdDirUseCase;

    private readonly IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;

    private readonly ILogger<CreateTrainUseCase> _logger;
    private readonly ITrainRepository _trainRepository;

    public CreateTrainUseCase(ITrainRepository trainRepository,
        IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase,
        ILogger<CreateTrainUseCase> logger,
        IGetJourneyByExternalIdUseCase getJourneyByExternalIdUseCase,
        IGetRouteByExternalJourneIdDirUseCase getRouteByExternalJourneIdDirUseCase)
    {
        _trainRepository = trainRepository;
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase = getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;
        _logger = logger;
        _getJourneyByExternalIdUseCase = getJourneyByExternalIdUseCase;
        _getRouteByExternalJourneIdDirUseCase = getRouteByExternalJourneIdDirUseCase;
    }

    public async Task<TrainEntity?> ExecuteAsync(string technicalKey, DateTime startupService, Direction direction,
        int externalJourneyId)
    {
        // Check if train exits
        var checkTrainEntity = await _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
            .ExecuteAsync(technicalKey, direction, externalJourneyId);

        if (checkTrainEntity != null) return checkTrainEntity;

        var journeyEntity = await _getJourneyByExternalIdUseCase.ExecuteAsync(externalJourneyId);
        if (journeyEntity == null)
        {
            _logger.LogWarning("Journey with external Id {ExternalJourneyId} not found",
                externalJourneyId);
            return null;
        }

        var journeyRoutesEntities =
            await _getRouteByExternalJourneIdDirUseCase.ExecuteAsync(journeyEntity.ExternalId, direction);

        var endAt = startupService.AddHours(1); // fallBack

        if (journeyRoutesEntities is { Count: > 0 })
        {
            var totalTimeStopped = journeyRoutesEntities.Sum(x => x.TimeStopped);
            var totalTimeNextStop = journeyRoutesEntities
                .Skip(1) // Skip the first stop
                .Sum(x => x.TimeNextStop);

            endAt = startupService.AddSeconds(totalTimeNextStop + totalTimeStopped);
        }

        // TODO: AGREGAR EL LA COMPROBACIÓN DEL ENCIERRE PARA AÑADIR LA '_C' Y EL TRUE
        // Create entity
        var newTrainEntity = new TrainEntity
        {
            Direction = direction,
            TechnicalKey = technicalKey,
            MieKey = string.Join("_", new List<string> // TODO: QUEDA AGREAR EL CODIGO DE LA EMPRESA
            {
                journeyEntity.LineNemonic,
                direction.ToString(),
                technicalKey,
                (startupService.Year - 1900).ToString(),
                (startupService.Month - 1).ToString(),
                startupService.Day.ToString()
            }),
            StartAt = startupService,
            TechnicalStartAt = startupService,
            EndAt = endAt,
            ExternalJourneyId = externalJourneyId
        };

        return (await _trainRepository.CreateMultiple([newTrainEntity])).FirstOrDefault();
    }
}
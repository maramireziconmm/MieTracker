using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class UpdateTrainTechnicalKeyUseCase : IUpdateTrainTechnicalKeyUseCase
{
    private readonly IGetJourneyByLineNemonicUseCase _getJourneyByLineNemonicUseCase;

    private readonly IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;

    private readonly ILogger<UpdateTrainTechnicalKeyUseCase> _logger;

    private readonly ITrainRepository _trainRepository;

    public UpdateTrainTechnicalKeyUseCase(IGetJourneyByLineNemonicUseCase getJourneyByLineNemonicUseCase,
        IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase,
        ILogger<UpdateTrainTechnicalKeyUseCase> logger, ITrainRepository trainRepository)
    {
        _getJourneyByLineNemonicUseCase = getJourneyByLineNemonicUseCase;
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase = getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;
        _logger = logger;
        _trainRepository = trainRepository;
    }

    public async Task<TrainEntity?> ExecuteAsync(string oldTechnicalKey, string newTechnicalKey,
        Direction direction, string lineNemonic)
    {
        // Buscar la línea del tren
        var journeyEntity = (await _getJourneyByLineNemonicUseCase.ExecuteAsync(lineNemonic, direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        }))?.Find(x => x.JourneyTypeId == direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        });

        if (journeyEntity == null)
        {
            _logger.LogWarning("Journey with nemonic {Nem} and dir {Dir} not found!",
                lineNemonic, direction);
            return null;
        }

        // Buscamos el tren
        var trainEntity =
            await _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase.ExecuteAsync(oldTechnicalKey, direction,
                journeyEntity.ExternalId);
        if (trainEntity == null)
        {
            _logger.LogWarning(
                "Train with technical key {TechKey}, dir {Dir} and journey id {JourneyId} not found!",
                oldTechnicalKey, direction, journeyEntity.ExternalId);
            return null;
        }

        if (trainEntity.TechnicalKey == newTechnicalKey)
        {
            _logger.LogInformation("Train {TrainName} have the same technicalKey, skipping update...",
                newTechnicalKey);
            return trainEntity;
        }

        trainEntity.TechnicalKey = newTechnicalKey;
        trainEntity.MieKey = trainEntity.MieKey.Replace(oldTechnicalKey, newTechnicalKey);

        var trainUpdate = await _trainRepository.UpdateOneAsync(trainEntity);
        _logger.LogInformation("Train {TrainName} was {StatusUpdate}",
            oldTechnicalKey,
            trainUpdate is null ? "NOT updated" : $"successfully updated to {newTechnicalKey}");

        return trainUpdate;
    }
}
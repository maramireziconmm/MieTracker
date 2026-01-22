using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class UpdateCurrentTrainTrackUseCase : IUpdateCurrentTrainTrackUseCase
{
    private readonly ILogger<UpdateCurrentTrainTrackUseCase> _logger;
    private readonly ITrainRepository _trainRepository;

    public UpdateCurrentTrainTrackUseCase(ITrainRepository trainRepository,
        ILogger<UpdateCurrentTrainTrackUseCase> logger)
    {
        _trainRepository = trainRepository;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(TrainEntity trainEntity, TrackEntity trackEntity)
    {
        trainEntity.ExternalCurrentTrackId = trackEntity.ExternalId;
        _logger.LogInformation("Train {TrainName} moved to -> {TrackDeno}",
            trainEntity.TechnicalKey, trackEntity.Denomination);
        return await _trainRepository.UpdateOneAsync(trainEntity) is not null;
    }
}
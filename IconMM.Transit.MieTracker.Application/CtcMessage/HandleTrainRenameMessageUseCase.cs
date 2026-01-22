using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Logging;
using JsonConvert = Newtonsoft.Json.JsonConvert;

namespace IconMM.Transit.MieTracker.Application.CtcMessage;

public class HandleTrainRenameMessageUseCase : IHandleTrainRenameMessageUseCase
{
    private readonly ILogger<HandleTrainRenameMessageUseCase> _logger;
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;
    private readonly ITrackQueryService _trackQueryService;
    private readonly IUpdateTechnicalKeyByExternalTrainIdUseCase _updateTechnicalKeyByExternalTrainIdUseCase;
    private readonly IUpdateTrainTechnicalKeyUseCase _updateTrainTechnicalKeyUseCase;

    public HandleTrainRenameMessageUseCase(IUpdateTrainTechnicalKeyUseCase updateTrainTechnicalKeyUseCase,
        ITrackQueryService trackQueryService,
        ILogger<HandleTrainRenameMessageUseCase> logger,
        IUpdateTechnicalKeyByExternalTrainIdUseCase updateTechnicalKeyByExternalTrainIdUseCase,
        IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase)
    {
        _updateTrainTechnicalKeyUseCase = updateTrainTechnicalKeyUseCase;
        _trackQueryService = trackQueryService;
        _logger = logger;
        _updateTechnicalKeyByExternalTrainIdUseCase = updateTechnicalKeyByExternalTrainIdUseCase;
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
    }

    public async Task ExecuteAsync(CtcMessageEntity message, MieEntity mieEntity)
    {
        var cvDeno = message.TrainDescription!.ChangeTrainOrder!.Cv;

        var trackEntity = await _trackQueryService.GetByDenominationAsync(cvDeno);
        if (trackEntity == null)
        {
            _logger.LogWarning("Track with denomination {Denomination} not found.",
                cvDeno);
            return;
        }

        var oldName = message.TrainDescription.ChangeTrainOrder.LastTrainNumber;
        var newName = message.TrainDescription.ChangeTrainOrder.ActualTrainNumber;

        var trainEntityAfterUpdate = await _updateTrainTechnicalKeyUseCase.ExecuteAsync(oldName,
            newName,
            trackEntity.Direction,
            message.TrainDescription.ChangeTrainOrder.Line.ToString());

        if (trainEntityAfterUpdate is null)
        {
            _logger.LogWarning("Train entity after update is null");
            return;
        }

        await _updateTechnicalKeyByExternalTrainIdUseCase.ExecuteAsync(oldName, newName,
            trainEntityAfterUpdate.ExternalId);

        // Extract mieEntity data to publish RabbitMQ message for each actions
        var adapterType =
            Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true,
                out var protocol)
                ? protocol
                : AdapterType.Mqtt;

        var configurationObject = mieEntity.Settings[Setting.ClientConfiguration];
        message.EventType = EventType.FRAME_RENAME_TRAIN;

        await _messagingPublisherFactoryUseCase.ExecuteAsync(
            JsonConvert.SerializeObject(message),
            adapterType,
            configurationObject,
            mieEntity.Id
        );
    }
}
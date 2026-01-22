using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.CtcMessage;

public class HandleTrainTeardownUseCase : IHandleTrainTeardownUseCase
{
    private readonly IDeleteMultipleTrainRouteUseCase _deleteMultipleTrainRouteUseCase;
    private readonly IDeleteMultipleTrainUseCase _deleteMultipleTrainUseCase;

    private readonly IGetAllTrainRouteByExternalTrainIdUseCase _getAllTrainRouteByExternalTrainIdUseCase;
    private readonly IGetJourneyByLineNemonicUseCase _getJourneyByLineNemonicUseCase;

    private readonly IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;

    private readonly ILogger<HandleTrainTeardownUseCase> _logger;
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;

    public HandleTrainTeardownUseCase(
        IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase,
        IGetJourneyByLineNemonicUseCase getJourneyByLineNemonicUseCase,
        ILogger<HandleTrainTeardownUseCase> logger,
        IDeleteMultipleTrainUseCase deleteMultipleTrainUseCase,
        IGetAllTrainRouteByExternalTrainIdUseCase getAllTrainRouteByExternalTrainIdUseCase,
        IDeleteMultipleTrainRouteUseCase deleteMultipleTrainRouteUseCase,
        IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase)
    {
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase = getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;
        _getJourneyByLineNemonicUseCase = getJourneyByLineNemonicUseCase;
        _logger = logger;
        _deleteMultipleTrainUseCase = deleteMultipleTrainUseCase;
        _getAllTrainRouteByExternalTrainIdUseCase = getAllTrainRouteByExternalTrainIdUseCase;
        _deleteMultipleTrainRouteUseCase = deleteMultipleTrainRouteUseCase;
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
    }

    public async Task ExecuteAsync(CtcMessageEntity message, MieEntity mieEntity)
    {
        var trainTechnicalKey = message.TrainDescription!.CancelTrainOrder!.CancelledTrain;
        var lineNemonic = message.TrainDescription!.CancelTrainOrder!.Line;

        var trainsToDelete = new List<TrainEntity>();
        var trainRoutesToDelete = new List<TrainRouteEntity>();

        // Extract mieEntity data to publish RabbitMQ message for each actions
        var adapterType =
            Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true,
                out var protocol)
                ? protocol
                : AdapterType.Mqtt;

        var configurationObject = mieEntity.Settings[Setting.ClientConfiguration];

        message.EventType = EventType.FRAME_DELETE_TRAIN;

        // Find train in the two directions
        foreach (var journeyDirection in (JourneyType[])[JourneyType.Inbound, JourneyType.Outbound])
        {
            // Check if train exists
            var journeyEntity = (await _getJourneyByLineNemonicUseCase
                    .ExecuteAsync(lineNemonic.ToString(), journeyDirection))?
                .Find(x => x.JourneyTypeId == journeyDirection);
            if (journeyEntity == null)
            {
                _logger.LogWarning("Journey with nemonic {Nemonic} in direction {Dir} not found!",
                    lineNemonic, journeyDirection);
                continue;
            }

            var trainDirection = journeyDirection switch
            {
                JourneyType.Outbound => Direction.Right,
                _ => Direction.Left
            };

            var trainEntity = await _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
                .ExecuteAsync(trainTechnicalKey, trainDirection, journeyEntity.ExternalId);

            if (trainEntity == null)
            {
                _logger.LogWarning("Train with technicalKey {TechnicalKey} dir {Dir} and " +
                                   "JourneyExternalId {JourneyExternalId} not found!",
                    trainTechnicalKey, trainDirection, journeyEntity.ExternalId);
                continue;
            }

            // If exists add it to the list
            trainsToDelete.Add(trainEntity);

            await _messagingPublisherFactoryUseCase.ExecuteAsync(
                JsonConvert.SerializeObject(message),
                adapterType,
                configurationObject,
                mieEntity.Id
            );

            var trainRoutesEntities =
                await _getAllTrainRouteByExternalTrainIdUseCase.ExecuteAsync(trainEntity.ExternalId);
            if (trainRoutesEntities == null)
            {
                _logger.LogWarning("Train route with train external id {TrainExternalId} not found!",
                    trainEntity.ExternalId);
                continue;
            }

            // If exists add it to the list
            trainRoutesToDelete.AddRange(trainRoutesEntities);
        }

        if (trainsToDelete.Any())
        {
            var resTrainsDelete = await _deleteMultipleTrainUseCase.ExecuteAsync(trainsToDelete);
            _logger.LogInformation("Trains with technicalKey {TrainTechnicalKey} were {TrainRes}",
                trainTechnicalKey, resTrainsDelete ? "successfully deleted" : "NOT deleted");
        }

        if (trainRoutesToDelete.Any())
        {
            var resTrainRoutesDelete = await _deleteMultipleTrainRouteUseCase.ExecuteAsync(trainRoutesToDelete);
            _logger.LogInformation(
                "TrainRoutes with technicalKey {TrainRoutesTechnicalKey} were {TrainRoutesRes}",
                trainTechnicalKey, resTrainRoutesDelete ? "successfully deleted" : "NOT deleted");
        }
    }
}
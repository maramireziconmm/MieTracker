using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.Frame;

public class HandleWrapperFrameChangeStreamUseCase : IHandleWrapperFrameChangeStreamUseCase
{
    private readonly ILogger _auditLogger;
    private readonly IGetMiesWithThirdPartyPublicationUseCase _getMiesWithThirdPartyPublicationUseCase;
    private readonly IInsertProcessedFrameUseCase _insertProcessedFramesRepository;
    private readonly ILogger<HandleWrapperFrameChangeStreamUseCase> _logger;
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;

    public HandleWrapperFrameChangeStreamUseCase(
        ILogger<HandleWrapperFrameChangeStreamUseCase> logger,
        ILoggerFactory loggerFactory,
        IInsertProcessedFrameUseCase insertProcessedFramesRepository,
        IGetMiesWithThirdPartyPublicationUseCase getMiesWithThirdPartyPublicationUseCase,
        IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase)
    {
        _logger = logger;
        _auditLogger = loggerFactory.CreateLogger("Audit");
        _insertProcessedFramesRepository = insertProcessedFramesRepository;
        _getMiesWithThirdPartyPublicationUseCase = getMiesWithThirdPartyPublicationUseCase;
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
    }

    public async Task ExecuteAsync(FrameEntity entity)
    {
        try
        {
            await _insertProcessedFramesRepository.ExecuteAsync(entity);

            _auditLogger.LogInformation("[DOMAIN_FRAME] {Frame}", JsonConvert.SerializeObject(entity));

            // Este caso de uso tiene cacheadas las entidades que tienen publicaciones de terceros habilitadas
            var targetMie = (await _getMiesWithThirdPartyPublicationUseCase.ExecuteAsync())
                .Find(m => m.Id == entity.MieId);

            if (targetMie == null)
            {
                _logger.LogInformation(
                    "MIE {MieId} is NOT enabled for third-party publication. Skipping...",
                    entity.MieId);
                return;
            }

            _logger.LogInformation(
                "MIE {MieId} is enabled for third-party publication. Publishing...",
                entity.MieId);
            try
            {
                await _messagingPublisherFactoryUseCase.ExecuteAsync(
                    entity.Content,
                    Enum
                        .TryParse<AdapterType>(targetMie.Settings[Setting.ClientProtocol], true,
                            out var protocol)
                        ? protocol
                        : AdapterType.Mqtt,
                    targetMie.Settings[Setting.ClientConfiguration],
                    targetMie.Id
                );
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error while publishing in RabbitMQ.");
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error while subscribing to the ChangeStream.");
        }
    }
}
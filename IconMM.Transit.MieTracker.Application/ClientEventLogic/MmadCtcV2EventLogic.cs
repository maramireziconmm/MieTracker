using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class MmadCtcV2EventLogic : IClientEventLogic
{
    private readonly IHandleDatabaseInitializationMessageUseCase _handleDatabaseInitializationMessageUseCase;
    private readonly IHandleFrameResponseToCtcMessage _handleFrameResponseToCtcMessage;
    private readonly IHandleStateChangeMessageUseCase _handleStateChangeMessageUseCase;
    private readonly ILogger<MmadCtcV2EventLogic> _logger;

    public MmadCtcV2EventLogic(ILogger<MmadCtcV2EventLogic> logger,
        IHandleDatabaseInitializationMessageUseCase handleDatabaseInitializationMessageUseCase,
        IHandleStateChangeMessageUseCase handleStateChangeMessageUseCase,
        IHandleFrameResponseToCtcMessage handleFrameResponseToCtcMessage)
    {
        _logger = logger;
        _handleDatabaseInitializationMessageUseCase = handleDatabaseInitializationMessageUseCase;
        _handleStateChangeMessageUseCase = handleStateChangeMessageUseCase;
        _handleFrameResponseToCtcMessage = handleFrameResponseToCtcMessage;
    }

    public ClientName ClientName => ClientName.MmadCtcV2;

    public async Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var message = JsonConvert.DeserializeObject<CtcV20MessageEntity>(entity.Content);

            if (message is null) return;

            switch (message.Event)
            {
                case EventType.INICIALIZACION_BD:
                case EventType.CAMBIO_ESTADO:
                    await _handleStateChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                    break;
                case EventType.RESPUESTA_A_CTC:
                    await _handleFrameResponseToCtcMessage.ExecuteAsync(message, mieEntity);
                    break;
                default:
                    _logger.LogWarning("Unknown event type: {EventType}", message.Event);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading frame content: {Content}", entity.Content);
        }
    }
}
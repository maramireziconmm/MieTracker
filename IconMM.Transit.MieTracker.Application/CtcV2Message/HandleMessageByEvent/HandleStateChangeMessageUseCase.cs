using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByEvent;

public class HandleStateChangeMessageUseCase : IHandleStateChangeMessageUseCase
{
    private readonly IHandleAtributesChangeMessageUseCase _handleAtributesChangeMessageUseCase;
    private readonly IHandleCvChangeMessageUseCase _handleCvChangeMessageUseCase;
    private readonly IHandleCvCreateMessageUseCase _handleCvCreateMessageUseCase;
    private readonly IHandleDisplayChangeMessageUseCase _handleDisplayChangeMessageUseCase;
    private readonly IHandleDisplayCreateMessageUseCase _handleDisplayCreateMessageUseCase;
    private readonly IHandleOtherElementsChangeMessageUseCase _handleOtherElementsChangeMessageUseCase;
    private readonly IHandleOtherElementsCreateMessageUseCase _handleOtherElementsCreateMessageUseCase;
    private readonly IHandleSatelliteChangeMessageUseCase _handleSatelliteChangeMessageUseCase;
    private readonly IHandleSatelliteCreateMessageUseCase _handleSatelliteCreateMessageUseCase;
    private readonly IHandleTimeChangeMessageUseCase _handleTimeChangeMessageUseCase;
    private readonly ILogger<HandleStateChangeMessageUseCase> _logger;

    public HandleStateChangeMessageUseCase(IHandleAtributesChangeMessageUseCase handleAtributesChangeMessageUseCase,
        IHandleCvChangeMessageUseCase handleCvChangeMessageUseCase,
        IHandleOtherElementsChangeMessageUseCase handleOtherElementsChangeMessageUseCase,
        IHandleOtherElementsCreateMessageUseCase handleOtherElementsCreateMessageUseCase,
        IHandleCvCreateMessageUseCase handleCvCreateMessageUseCase,
        ILogger<HandleStateChangeMessageUseCase> logger,
        IHandleDisplayChangeMessageUseCase handleDisplayChangeMessageUseCase,
        IHandleSatelliteChangeMessageUseCase handleSatelliteChangeMessageUseCase,
        IHandleSatelliteCreateMessageUseCase handleSateliteCreateMessageUseCase,
        IHandleDisplayCreateMessageUseCase handleDisplayCreateMessageUseCase,
        IHandleTimeChangeMessageUseCase handleTimeChangeMessageUseCase)
    {
        _handleAtributesChangeMessageUseCase = handleAtributesChangeMessageUseCase;
        _handleCvChangeMessageUseCase = handleCvChangeMessageUseCase;
        _handleOtherElementsChangeMessageUseCase = handleOtherElementsChangeMessageUseCase;
        _handleOtherElementsCreateMessageUseCase = handleOtherElementsCreateMessageUseCase;
        _handleCvCreateMessageUseCase = handleCvCreateMessageUseCase;
        _logger = logger;
        _handleDisplayChangeMessageUseCase = handleDisplayChangeMessageUseCase;
        _handleSatelliteChangeMessageUseCase = handleSatelliteChangeMessageUseCase;
        _handleSatelliteCreateMessageUseCase = handleSateliteCreateMessageUseCase;
        _handleDisplayCreateMessageUseCase = handleDisplayCreateMessageUseCase;
        _handleTimeChangeMessageUseCase = handleTimeChangeMessageUseCase;
    }

    public async Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        /*probablemente debamos buscar el elemento por el id, que sera el id externo que nos marcaran ellos*/
        switch (message.ElementType)
        {
            // 5.2.1 Mensaje de inicialización de circuitos de vía 
            case ElementType.CIRCUITO_VIA_FLAG when message.Event == EventType.INICIALIZACION_BD:
                await _handleCvCreateMessageUseCase.ExecuteAsync(message, mieEntity);
                break;
            // 5.3.1 Mensaje de cambio de estado de circuitos de vía 
            case ElementType.CIRCUITO_VIA_FLAG when message.Event == EventType.CAMBIO_ESTADO:
                await _handleCvChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            // 5.3.3 Mensaje de cambio de otros elementos 
            case ElementType.SENAL_FLAG when message.Event == EventType.CAMBIO_ESTADO:
            case ElementType.VUELTA_AUTOMATICA_FLAG when message.Event == EventType.CAMBIO_ESTADO:
            case ElementType.ENCLAVADO_DE_AGUJA_FLAG when message.Event == EventType.CAMBIO_ESTADO:
            case ElementType.LANZADERA_FLAG when message.Event == EventType.CAMBIO_ESTADO:
            case ElementType.LANZADERA_FLAG when message.Event == EventType.CAMBIO_ESTADO:
                //update de los estados de los elementos
                await _handleOtherElementsChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;
            // 5.2.3 Mensaje de inicialización de otros elementos 
            case ElementType.SENAL_FLAG when message.Event == EventType.INICIALIZACION_BD:
            case ElementType.VUELTA_AUTOMATICA_FLAG when message.Event == EventType.INICIALIZACION_BD:
            case ElementType.ENCLAVADO_DE_AGUJA_FLAG when message.Event == EventType.INICIALIZACION_BD:
            case ElementType.LANZADERA_FLAG when message.Event == EventType.INICIALIZACION_BD:
            case ElementType.LANZADERA_FLAG when message.Event == EventType.INICIALIZACION_BD:
                //creacion de los elementos
                await _handleOtherElementsCreateMessageUseCase.ExecuteAsync(message, mieEntity);
                break;
            case ElementType.ULTIMO_ELEM_FLAG:
                //no se que es esto exactamente
                break;
            // 5.3.4 Mensajes de cambio de hora 
            case ElementType.CAMBIO_HORA_FLAG:
                //update de la hora(?)
                await _handleTimeChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            case ElementType.ORDEN_TELEIND_FLAG when message.Event == EventType.INICIALIZACION_BD:
                //create de los estados de los teleindicadores
                await _handleDisplayCreateMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            //5.3.5 Mensajes de órdenes a los teleindicadores 
            case ElementType.ORDEN_TELEIND_FLAG when message.Event == EventType.CAMBIO_ESTADO:
                //update de los estados de los teleindicadores
                await _handleDisplayChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            //5.3.6 Mensajes de órdenes de cambio de atributos a los teleindicadores 
            case ElementType.CAMBIO_ATRIBUTOS_FLAG:
                //update de los atributos de los trenes(?)
                await _handleAtributesChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            case ElementType.ESTADO_SATELITE_FLAG when message.Event == EventType.INICIALIZACION_BD:
                //Creacion de la hora del satelite(?)
                await _handleSatelliteCreateMessageUseCase.ExecuteAsync(message, mieEntity);
                break;

            // 5.3.2 Mensaje de inicialización del estado del satélite 
            case ElementType.ESTADO_SATELITE_FLAG when message.Event == EventType.CAMBIO_ESTADO:
                //update de la hora del satelite(?)
                await _handleSatelliteChangeMessageUseCase.ExecuteAsync(message, mieEntity);
                break;
            //todo implementar los casos de uso cuando sepamos como vamos a tener que poner las entitdades
            default:

                _logger.LogWarning("Unknown element type: {ElementType}",
                    message.ElementType);
                break;
        }
    }
}
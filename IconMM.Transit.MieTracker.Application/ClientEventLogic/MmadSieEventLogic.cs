using System.Xml.Serialization;
using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class MmadSieEventLogic : IClientEventLogic
{
    private readonly IHandleEstAgrupListUseCase _handleEstAgrupListUseCase;

    private readonly IHandleOlCvMessageUseCase _handleOlCvMessage;
    private readonly IHandleTrainRenameMessageUseCase _handleTrainRenameMessageUseCase;
    private readonly IHandleTrainTeardownUseCase _handleTrainTeardownUseCase;
    private readonly ILogger<MmadSieEventLogic> _logger;
    private readonly XmlSerializer _serializer;

    public MmadSieEventLogic(IHandleOlCvMessageUseCase handleOlCvMessage,
        IHandleTrainRenameMessageUseCase handleTrainRenameMessageUseCase,
        IHandleTrainTeardownUseCase handleTrainTeardownUseCase,
        ILogger<MmadSieEventLogic> logger,
        IHandleEstAgrupListUseCase handleEstAgrupListUseCase,
        [FromKeyedServices("MMAD_CTCSE_SERIALIZER")]
        XmlSerializer serializer)
    {
        _handleOlCvMessage = handleOlCvMessage;
        _handleTrainRenameMessageUseCase = handleTrainRenameMessageUseCase;
        _handleTrainTeardownUseCase = handleTrainTeardownUseCase;
        _logger = logger;
        _handleEstAgrupListUseCase = handleEstAgrupListUseCase;
        _serializer = serializer;
    }

    public ClientName ClientName => ClientName.MmadSie;

    public async Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var reader = new StringReader(entity.Content);
            var message = _serializer.Deserialize(reader) as CtcMessageEntity;

            if (message?.OlCv != null)
                await _handleOlCvMessage.ExecuteAsync(message, mieEntity);

            if (message?.TrainDescription?.ChangeTrainOrder != null)
                await _handleTrainRenameMessageUseCase.ExecuteAsync(message, mieEntity);

            if (message?.TrainDescription?.CancelTrainOrder != null)
                await _handleTrainTeardownUseCase.ExecuteAsync(message, mieEntity);

            if (message?.EstAgrup?.EstElemList != null && message.EstAgrup?.EstElemList
                    .Any(x => x is { Tipo: 45 }) == true)
                await _handleEstAgrupListUseCase.ExecuteAsync(message, mieEntity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reading frame content: {Content}", entity.Content);
        }

        /*
         * TIPOS DE EVENTOS:
         *  <OlCv> -> <Flag> -> True = Ocupación (Tipo 4)
         *  <OlCv> -> <Flag> -> False = Liberación (Tipo 5)
         */

        /*
         * COMO SE SI EL MENSAJE ES UN TRIGGER?
         * 1 - El Id del sistema_externo es el de la MIE del cliente
         * 2 - Comprobar si el nombre del CV es el mismo
         * 3 - Comprobar sentido de la marcha (0 => derecha | 1 => izquierda)
         * 4 - Traducir flag a id de evento de transIT (true => Id 20 | false => Id 21) para compararlo
         *
         * Si todo esto se cumple y tenemos un trigger hay que mirar que evento hay que generar: evento_to_generate_id
         * TODO: preguntar a lale si el evento que hay que generar es el de grupos_eventos o tipo_evento por FK
         *
         * 5* - Traducir evento a generar en mensaje (TrainMovementEntity)
         */

        /*
         * 1. Transformar frame a CtcSeEntity
         * 2. Extraer el tipo de evento
         * 3. Comprobar si los parámetros del mensaje es un trigger (TriggerQueryService)
         */
    }
}
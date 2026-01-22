using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class AdifSiaEventLogic : IClientEventLogic
{
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;

    public AdifSiaEventLogic(IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase)
    {
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
    }

    public ClientName ClientName => ClientName.AdifSia;

    /// <summary>
    ///     Procesa el frame recibido y lo publica en la plataforma de mensajería configurada para el MIE.
    ///     El método envía el contenido del <paramref name="entity" /> tal cual al publicador determinado
    ///     por la configuración del <paramref name="mieEntity" />.
    /// </summary>
    /// <param name="entity">
    ///     Entidad del frame entrante que contiene el contenido a publicar (por ejemplo, Base64 o texto según
    ///     protocolo).
    /// </param>
    /// <param name="mieEntity">
    ///     Entidad MIE que contiene la configuración (protocol, configuration, id) usada para determinar
    ///     el adaptador y la configuración de publicación.
    /// </param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>Una <see cref="Task" /> que representa la operación asincrónica de publicación.</returns>
    public async Task ExecuteAsync(FrameEntity entity, MieEntity mieEntity,
        CancellationToken cancellationToken = default)
    {
        await _messagingPublisherFactoryUseCase.ExecuteAsync(
            entity.Content,
            Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true,
                out var protocol)
                ? protocol
                : AdapterType.Mqtt,
            mieEntity.Settings[Setting.ClientConfiguration],
            mieEntity.Id
        );
    }
}
namespace IconMM.Transit.MieTracker.Domain.Application.Messaging;

public interface IStartSiaWebSocketServerUseCase
{
    /// <summary>
    ///     Inicia el servidor WebSocket SIA y comienza la publicación de mensajes.
    /// </summary>
    Task ExecuteAsync();
}
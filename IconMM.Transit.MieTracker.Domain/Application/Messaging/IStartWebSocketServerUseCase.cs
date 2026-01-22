namespace IconMM.Transit.MieTracker.Domain.Application.Messaging;

public interface IStartWebSocketServerUseCase
{
    /// <summary>
    ///     Método para iniciar el servidor WebSocket
    /// </summary>
    /// <returns></returns>
    Task ExecuteAsync();
}
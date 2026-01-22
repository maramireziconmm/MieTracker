namespace IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;

public interface IWebSocketServer
{
    /// <summary>
    ///     Método para iniciar el modo servidor WebSocket
    /// </summary>
    /// <param name="port">Puerto de inicio, por defecto 4047</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task StartWebSocketServerAsync(int port = 4047, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Método para iniciar el modo servidor MIE
    /// </summary>
    /// <param name="port"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task StartSocketMieServerAsync(int port = 4047, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Método para detener el servidor WebSocket
    /// </summary>
    void StopServer();

    /// <summary>
    ///     Método para publicar un mensaje a los clientes conectados en al servidor WebSocket
    /// </summary>
    /// <param name="message">El mensaje que se quiere transmitir</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task PublishMessageAsync(string message, CancellationToken cancellationToken = default);
}
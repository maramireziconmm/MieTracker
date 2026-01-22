namespace IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;

public interface ISiaWebSocketServer : IAsyncDisposable
{
    Task StartSiaWebSocketServerAsync(int port, CancellationToken ct = default);
    Task PublishMessageAsync(string message, CancellationToken ct = default);
    void StopServer();
}
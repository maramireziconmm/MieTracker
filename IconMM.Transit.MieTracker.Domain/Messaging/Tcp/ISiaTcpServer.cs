namespace IconMM.Transit.MieTracker.Domain.Messaging.Tcp;

public interface ISiaTcpServer : IAsyncDisposable
{
    Task StartSiaTcpServerAsync(int port, CancellationToken cancellationToken = default);
    Task PublishMessageAsync(string message, CancellationToken ct = default);
}
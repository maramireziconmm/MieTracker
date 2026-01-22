namespace IconMM.Transit.MieTracker.Domain.Messaging.Tcp;

public interface IMieTcpServer
{
    Task StartMieTcpServerAsync(int port);
    Task SendFrameAsync(byte[] frame, CancellationToken ct = default);
}
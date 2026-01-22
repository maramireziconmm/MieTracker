using System.Net.Sockets;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging;

public class MieTcpConnectionStateDto
{
    public MieTcpConnectionStateDto(string uri = "")
    {
        Uri = uri;
    }

    public string Uri { get; set; }
    public TcpClient? Client { get; set; }
    public NetworkStream? Stream { get; set; }
    public CancellationTokenSource Cts { get; set; } = new();
    public Task? Runner { get; set; }
    public TaskCompletionSource<bool>? WaitingAck { get; set; }
}
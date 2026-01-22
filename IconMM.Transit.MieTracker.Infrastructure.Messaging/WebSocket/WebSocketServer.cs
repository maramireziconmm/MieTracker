using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using IconMM.Transit.MieTracker.Domain.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.WebSocket;

public class WebSocketServer : IWebSocketServer
{
    private readonly ConcurrentDictionary<string, DateTime> _activeConnections = new();
    private readonly ConcurrentDictionary<string, System.Net.WebSockets.WebSocket> _clients = new();
    private readonly ILogger<WebSocketServer> _logger;
    private readonly IMessagingMetrics _metrics;
    private readonly SemaphoreSlim _semaphoreSlim = new(0, 10);
    private HttpListener? _listener;
    private NetworkStream? _networkStream;
    private TcpListener? _tcpListener;

    public WebSocketServer(ILogger<WebSocketServer> logger, IMessagingMetrics metrics)
    {
        _logger = logger;
        _metrics = metrics;
    }

    public async Task StartSocketMieServerAsync(int port = 4047, CancellationToken cancellationToken = default)
    {
        try
        {
            // Iniciar Tcp Listener
            _tcpListener = new TcpListener(IPAddress.Loopback, port);
            _tcpListener.Start();

            _logger.LogInformation("MieDto Socket listening on port {Port}", port);

            while (!cancellationToken.IsCancellationRequested)
            {
                var client = await _tcpListener.AcceptTcpClientAsync(cancellationToken);
                _logger.LogInformation("Client connected");

                _networkStream = client.GetStream();

                // Init communication process
                var initCommunicationProcessFrame = new byte[26];
                ushort sequence = 0;
                int bytesRead;

                try
                {
                    bytesRead = await _networkStream.ReadAsync(initCommunicationProcessFrame, 0,
                        initCommunicationProcessFrame.Length, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while reading communication process");
                    return;
                }

                if (bytesRead < initCommunicationProcessFrame.Length || initCommunicationProcessFrame[1] != 13)
                {
                    client.Close();
                    _logger.LogInformation("Invalid init communication frame size");
                    return;
                }

                var sender = Encoding.ASCII.GetString(initCommunicationProcessFrame[2..6]).Trim();
                var receiver = Encoding.ASCII.GetString(initCommunicationProcessFrame[6..10]).Trim();

                _logger.LogInformation("Received message from {Sender} to {Receiver}", sender, receiver);

                CheckSequence(initCommunicationProcessFrame, sequence);

                // Send ACK
                await _networkStream.WriteAsync(Ack(sender, receiver, sequence), cancellationToken);
                ++sequence;

                // At this point the initialization is succeed, now listen for message subscription
                var frame = new byte[255];
                while (frame[1] != 17)
                {
                    _logger.LogInformation("Message type {MessageType}", frame[1]);
                    if (!NextFrame(_networkStream, frame))
                    {
                        _logger.LogWarning("No data received from client");
                        Thread.Sleep(100000);
                        return;
                    }

                    if (frame[1] == 30) _logger.LogInformation("Got a subscription message");

                    ++sequence;
                    CheckSequence(frame, sequence);
                    await _networkStream.WriteAsync(Ack(sender, receiver, sequence), cancellationToken);
                    ++sequence;
                }

                _logger.LogInformation("Subscription message received");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting MieWebSocket server");
        }
    }

    public async Task StartWebSocketServerAsync(int port = 4047, CancellationToken cancellationToken = default)
    {
        try
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://localhost:{port}/");
            _listener.Start();

            _logger.LogInformation("WebSocket server listening on port {Port}", port);

            while (!cancellationToken.IsCancellationRequested)
            {
                HttpListenerContext context;

                try
                {
                    context = await _listener.GetContextAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogInformation(ex, "Listener stopped or canceled");
                    _metrics.IncrementWebSocketError();
                    break;
                }

                if (!context.Request.IsWebSocketRequest)
                {
                    // Si no es una solicitud WebSocket, rechaza
                    context.Response.StatusCode = 400;
                    context.Response.StatusDescription = "Bad Request - No es una conexión WebSocket";
                    context.Response.Close();
                    continue;
                }

                var webSocketConnection = (await context.AcceptWebSocketAsync(null)).WebSocket;

                var connectionId = Guid.NewGuid().ToString();

                _metrics.IncrementWebSocketConnectionAccepted();
                _metrics.IncrementWebSocketConnectionsCurrent(1);

                // Store dateTime to calculate avg connected time
                _activeConnections[connectionId] = DateTime.UtcNow;
                _clients.TryAdd(connectionId, webSocketConnection);

                _semaphoreSlim.Release();

                _logger.LogInformation("WebSocket connection accepted on port {Port}", port);
                _ = Task.Run(() => HandleWebSocketConnection(webSocketConnection, connectionId, cancellationToken),
                    cancellationToken);
            }

            _listener?.Stop();
            _listener?.Close();
            _semaphoreSlim.Release();
            _logger.LogInformation("WebSocket server stopped");
            _metrics.IncrementWebSocketConnectionClosed("normal");
        }
        catch (Exception ex)
        {
            _metrics.IncrementWebSocketError();
            _logger.LogError(ex, "Error starting WebSocket server");
        }
    }

    public void StopServer()
    {
        _listener?.Stop();
    }

    public async Task PublishMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        try
        {
            await _semaphoreSlim.WaitAsync(cancellationToken);

            var buffer = Encoding.UTF8.GetBytes(message);
            var segment = new ArraySegment<byte>(buffer);

            var disconnectedClients = new List<string>();

            foreach (var webSocket in _clients)
            {
                var webSocketConnection = webSocket.Value;

                // Comprobar si está conectado
                if (webSocketConnection.State != WebSocketState.Open)
                {
                    _logger.LogWarning("WebSocket client {ClientId} is not open. Removing...", webSocket.Key);
                    disconnectedClients.Add(webSocket.Key);
                    continue; // Sigue con los demás
                }

                try
                {
                    await webSocketConnection.SendAsync(segment, WebSocketMessageType.Text, true, cancellationToken);
                    // _logger.LogInformation("Message sent to WebSocket client {ClientId}", webSocket.Key);
                    _metrics.IncrementWebSocketMessagesSent();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending message to WebSocket client {ClientId}, removing...",
                        webSocket.Key);
                    disconnectedClients.Add(webSocket.Key); // Marca para limpiar
                }
            }

            // Limpia fuera del foreach (importante: no modifiques el diccionario mientras iteras sobre él)
            foreach (var key in disconnectedClients)
            {
                _clients.TryRemove(key, out _);
                _activeConnections.TryRemove(key, out _); // Limpia también aquí si quieres
            }

            _semaphoreSlim.Release();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error publishing message");
        }
    }

    private async Task HandleWebSocketConnection(System.Net.WebSockets.WebSocket webSocketConnection,
        string connectionId,
        CancellationToken cancellationToken)
    {
        var buffer = new byte[1024 * 4];

        try
        {
            while (webSocketConnection.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var result = await webSocketConnection.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                // Si el cliente envía un mensaje de cierre o se desconecta...
                if (result.MessageType != WebSocketMessageType.Close && result.Count != 0) continue;

                _logger.LogInformation("WebSocket client {ConnectionId} disconnected.", connectionId);
                break;

                // Si quieres, procesa mensajes recibidos aquí (no obligatorio si sólo envías)
            }
        }
        catch (OperationCanceledException)
        {
            // Ignorado si es por cancelación del token
        }
        catch (Exception ex)
        {
            _metrics.IncrementWebSocketError();
            _logger.LogError(ex, "Error in WebSocket receive loop");
        }
        finally
        {
            // Limpia recursos, elimina el socket de tu colección de conexiones, etc.
            try
            {
                _metrics.IncrementWebSocketConnectionsCurrent(-1);
                _metrics.IncrementWebSocketConnectionClosed("forced-from-the-client");

                if (webSocketConnection.State == WebSocketState.Open)
                    await webSocketConnection.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing",
                        CancellationToken.None);

                if (_activeConnections.TryRemove(connectionId, out var startedAt))
                {
                    var duration = (DateTime.UtcNow - startedAt).TotalSeconds;
                    _metrics.RecordWebSocketConnectionDuration(duration);
                }

                _clients.TryRemove(connectionId, out _);
            }
            catch
            {
                /* Ignora errores de cierre */
            }
        }
    }


    private static ushort FrameSequence(byte[] frame)
    {
        return (ushort)((frame[23] << 8) | frame[22]);
    }

    private void CheckSequence(byte[] frame, ushort sequence)
    {
        var frameSequence = FrameSequence(frame);
        if (frameSequence != sequence)
        {
            _logger.LogError("Invalid sequence {FrameSequence}, it should be {Sequence}", frameSequence, sequence);
            return;
        }

        _logger.LogInformation("Sequence {Sequence} ok", sequence);
    }

    private byte[] Ack(string sender, string receiver, ushort sequence)
    {
        var frame = new byte[26];
        frame[0] = 24;
        frame[1] = 18;

        Buffer.BlockCopy(Encoding.ASCII.GetBytes(sender), 0, frame, 2, 4);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(receiver), 0, frame, 6, 4);

        var formattedDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
        var bytesDate = Encoding.ASCII.GetBytes(formattedDateTime);
        Buffer.BlockCopy(bytesDate, 0, frame, 10, 14);
        Buffer.BlockCopy(BitConverter.GetBytes(sequence), 0, frame, 22, 2);

        _logger.LogInformation("ACK of size {FrameLength}", frame.Length);
        return frame;
    }

    private bool NextFrame(NetworkStream stream, byte[] frame)
    {
        // Read length byte
        var bytesRead = stream.Read(frame, 0, 1);

        // First element contains the size of the body - 1, but we already read first byte so this is why only +1
        var messageSize = frame[0] + 1;

        if (bytesRead == 0)
        {
            _logger.LogWarning("No data received from client");
            return false;
        }

        var totalRead = bytesRead;
        bytesRead = stream.Read(frame, 1, messageSize + 1);
        totalRead += bytesRead;
        if (bytesRead == 0)
        {
            _logger.LogWarning("No body received from client");
            return false;
        }

        _logger.LogInformation("Total bytes read: {TotalRead}", totalRead);
        return true;
    }
}
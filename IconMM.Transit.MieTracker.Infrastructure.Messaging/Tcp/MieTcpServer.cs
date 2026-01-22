using System.Net;
using System.Net.Sockets;
using System.Text;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Tcp;

public class MieTcpServer : IMieTcpServer
{
    private readonly ILogger _auditLogger;

    private readonly List<TcpClient> _clients = new();
    private readonly CancellationTokenSource _cts = new();
    private readonly ILogger<MieTcpServer> _logger;

    // Semáforo para NO enviar datos hasta que haya al menos un cliente conectado
    private readonly SemaphoreSlim _sendGate = new(0, 1);
    private readonly object _sync = new();

    private TcpListener? _listener;

    public MieTcpServer(ILogger<MieTcpServer> logger, ILoggerFactory loggerFactory)
    {
        _logger = logger;
        _auditLogger = loggerFactory.CreateLogger("Audit");
    }

    /// <summary>
    ///     Arranca un servidor MIE “fake” que acepta conexiones del MieTcpClient
    ///     y simula la negociación respondiendo con ACKs válidos.
    /// </summary>
    public async Task StartMieTcpServerAsync(int port)
    {
        if (_listener != null)
        {
            _logger.LogWarning("MIE TCP server already started on port {Port}", port);
            return;
        }

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _logger.LogInformation("[MieTcpServer] Listening on TCP port {Port}", port);

        try
        {
            while (!_cts.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(_cts.Token);
                _ = HandleClientAsync(client, _cts.Token);
            }
        }
        catch (OperationCanceledException)
        {
            // cierre normal
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[MieTcpServer] Error in accept loop.");
        }
    }

    /// <summary>
    ///     Envía un frame MIE al cliente conectado.
    ///     Respeta la lógica del semáforo: se bloquea hasta que haya al menos una conexión activa.
    /// </summary>
    public async Task SendFrameAsync(byte[] frame, CancellationToken ct = default)
    {
        if (frame == null || frame.Length == 0)
            throw new ArgumentException("Frame must not be null or empty.", nameof(frame));

        // No mandes nada hasta que haya al menos un cliente conectado
        await _sendGate.WaitAsync(ct);
        try
        {
            TcpClient? client;
            lock (_sync)
            {
                client = _clients.FirstOrDefault(c => c.Connected);
            }

            if (client is null)
            {
                _logger.LogWarning("[MieTcpServer] No connected clients to send frame.");
                return;
            }

            var stream = client.GetStream();
            await stream.WriteAsync(frame, 0, frame.Length, ct);

            _auditLogger.LogInformation("[SERVER_SENT_FRAME] {FrameHex}", Convert.ToHexString(frame));
        }
        finally
        {
            // Devolvemos el permiso para futuras escrituras
            _sendGate.Release();
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        try
        {
            lock (_sync)
            {
                _clients.Add(client);
            }

            var remote = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
            _logger.LogInformation("[MieTcpServer] Client connected from {Remote}", remote);

            // Ya hay al menos un cliente → liberamos el semáforo si estaba a 0
            if (_sendGate.CurrentCount == 0)
                _sendGate.Release();

            var stream = client.GetStream();

            while (!ct.IsCancellationRequested)
            {
                var frame = await ReadOneFrameAsync(stream, ct);
                if (frame is null)
                {
                    _logger.LogInformation("[MieTcpServer] Client {Remote} disconnected.", remote);
                    break;
                }

                _auditLogger.LogInformation("[SERVER_RX_FRAME] {FrameHex}", Convert.ToHexString(frame));

                // Si el cliente nos envía un ACK (evento 18), no hace falta responder
                var eventId = frame[1];
                if (eventId == 18)
                {
                    _logger.LogDebug("[MieTcpServer] Received ACK from client. No response needed.");
                    continue;
                }

                // Simulamos negociación: para cada mensaje recibido, respondemos con un ACK válido
                var ack = BuildAckFor(frame);
                await stream.WriteAsync(ack, 0, ack.Length, ct);

                _logger.LogInformation(
                    "[MieTcpServer] Sent ACK for event {EventId}. ReqLen={ReqLen}, AckLen={AckLen}",
                    eventId, frame[0], ack[0]);

                _auditLogger.LogInformation("[SERVER_TX_ACK] {AckHex}", Convert.ToHexString(ack));
            }
        }
        catch (OperationCanceledException)
        {
            // cierre normal
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[MieTcpServer] Error in client handler.");
        }
        finally
        {
            lock (_sync)
            {
                _clients.Remove(client);
            }

            try
            {
                client.Close();
            }
            catch
            {
                // ignored
            }

            _logger.LogInformation("[MieTcpServer] Client connection closed.");

            // Si ya no hay clientes, vaciamos el semáforo (para que futuros envíos se vuelvan a bloquear)
            if (_clients.Count == 0)
            {
                while (_sendGate.CurrentCount > 0 && _sendGate.Wait(0))
                {
                }

                _logger.LogInformation("[MieTcpServer] No clients connected. Send gate reset.");
            }
        }
    }

    /// <summary>
    ///     Lee un frame MIE completo: [LEN][EVENT][PAYLOAD...].
    ///     LEN = nº de bytes del payload, SIN contar LEN ni EVENT.
    ///     Devuelve null si el remoto cierra antes de completar.
    /// </summary>
    private static async Task<byte[]?> ReadOneFrameAsync(NetworkStream stream, CancellationToken ct)
    {
        // 1) Leer cabecera (LEN + EVENT)
        var head = new byte[2];
        if (!await ReadExactAsync(stream, head, 0, 2, ct))
            return null;

        int payloadLen = head[0];
        var eventId = head[1];

        if (payloadLen <= 0)
            return null;

        var frame = new byte[2 + payloadLen];
        frame[0] = head[0];
        frame[1] = head[1];

        // 2) Leer payload
        if (!await ReadExactAsync(stream, frame, 2, payloadLen, ct))
            return null;

        return frame;
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count,
        CancellationToken ct)
    {
        var total = 0;
        while (total < count)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(offset + total, count - total), ct);
            if (n == 0)
                return false; // remoto cerró
            total += n;
        }

        return true;
    }

    /// <summary>
    ///     Construye un ACK MIE v4 válido (evento 18, longitud 24 → frame total 26 bytes)
    ///     a partir del frame recibido:
    ///     Payload ACK = Emisor(4), Dest(4), Fecha(14), Secuencia(2)
    ///     Emisor = destinatario del mensaje recibido, Dest = emisor del mensaje recibido.
    /// </summary>
    private static byte[] BuildAckFor(byte[] requestFrame)
    {
        if (requestFrame.Length < 26)
        {
            // Frame mínimo para tener Emisor(4), Dest(4), Fecha(14), Seq(2)
            // Construimos de forma genérica.
        }

        // LEN original y EVENT no importan: ACK siempre será LEN=24, EVENT=18
        const byte ackPayloadLen = 24;
        const byte ackEventId = 18;

        var ack = new byte[1 + 1 + ackPayloadLen];
        ack[0] = ackPayloadLen; // LEN (payload)
        ack[1] = ackEventId; // EVENT = 18 (ACK)

        // Si el frame recibido tiene formato estándar: Emisor(4), Dest(4), Fecha(14), Seq(2) en el payload:
        // [0] LEN, [1] EVENT, [2..5] Emisor, [6..9] Dest, [10..23] Fecha, [24..25] Secuencia

        var reqEmisor = ReadAsciiSafe(requestFrame, 2, 4);
        var reqDest = ReadAsciiSafe(requestFrame, 6, 4);
        var now = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

        // Emisor del ACK = destinatario del request
        var ackEmisor = string.IsNullOrWhiteSpace(reqDest) ? "MIE1" : PadOrTrim(reqDest, 4);
        // Dest del ACK = emisor del request
        var ackDest = string.IsNullOrWhiteSpace(reqEmisor) ? "SEE1" : PadOrTrim(reqEmisor, 4);

        Encoding.ASCII.GetBytes(ackEmisor, 0, 4, ack, 2); // [2..5]
        Encoding.ASCII.GetBytes(ackDest, 0, 4, ack, 6); // [6..9]
        Encoding.ASCII.GetBytes(now, 0, 14, ack, 10); // [10..23]

        // Secuencia: si el request tiene al menos 2 bytes de secuencia, los copiamos; si no, 0x0000
        if (requestFrame.Length >= 26)
        {
            ack[24] = requestFrame[24];
            ack[25] = requestFrame[25];
        }
        else
        {
            ack[24] = 0x00;
            ack[25] = 0x00;
        }

        return ack;
    }

    private static string ReadAsciiSafe(byte[] buffer, int offset, int count)
    {
        if (buffer.Length < offset + count)
            return string.Empty;

        return Encoding.ASCII.GetString(buffer, offset, count).Trim();
    }

    private static string PadOrTrim(string value, int len)
    {
        value ??= string.Empty;
        value = value.Trim();
        if (value.Length > len) return value[..len];
        return value.PadRight(len, ' ');
    }

    public async ValueTask DisposeAsync()
    {
        _cts.Cancel();

        try
        {
            _listener?.Stop();
        }
        catch
        {
            // ignored
        }

        List<TcpClient> clients;
        lock (_sync)
        {
            clients = _clients.ToList();
            _clients.Clear();
        }

        foreach (var client in clients)
            try
            {
                client.Close();
            }
            catch
            {
                // ignored
            }

        _sendGate.Dispose();
        _cts.Dispose();

        await Task.CompletedTask;
    }
}
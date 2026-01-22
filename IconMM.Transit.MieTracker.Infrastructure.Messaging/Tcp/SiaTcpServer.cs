using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Tcp;

/// <summary>
///     Servidor SIA sobre TCP “crudo” (sin WebSocket).
///     Replica la lógica del SiaWebSocketServer:
///     - Negociación por pasos: 13 -> 8 -> 30 -> 17 (ACK 18/24 en cada paso)
///     - Publicación bloqueada por SemaphoreSlim hasta completar una negociación
///     - Gestión de múltiples clientes y limpieza ordenada
/// </summary>
public class SiaTcpServer : ISiaTcpServer
{
    // ==================== Publicación ====================
    // Igual que en tu WS: el mensaje llega como línea de log con hex tras el prefijo del logger
    private const string LogDatePattern =
        @"^\d{4}-\d{2}-\d{2}\s\d{2}:\d{2}:\d{2}\.\d{3}\s[+-]\d{2}:\d{2}\s\[INF\]\s\[FRAME_LOG\]\s?";

    // Clientes activos tras negociar OK
    private readonly ConcurrentDictionary<Guid, TcpClient> _clients = new();
    private readonly ILogger<SiaTcpServer> _logger;

    // Publicaciones se habilitan tras la primera negociación OK
    private readonly SemaphoreSlim _semaphoreSlim = new(0, 10);
    private CancellationTokenSource? _cts;
    private TcpListener? _listener;

    public SiaTcpServer(ILogger<SiaTcpServer> logger)
    {
        _logger = logger;
    }

    // API similar a la de tu WS, cambiando el nombre
    public Task StartSiaTcpServerAsync(int port, CancellationToken ct = default)
    {
        return StartAsync(port, ct);
    }

    public async Task PublishMessageAsync(string message, CancellationToken ct = default)
    {
        // Espera hasta que haya al menos una negociación ok
        await _semaphoreSlim.WaitAsync(ct);
        try
        {
            if (_clients.IsEmpty) return;

            var cleanedPayload = LogCleaner(message);
            if (cleanedPayload.Length < 2) return;

            // tipo permitido
            if (cleanedPayload[1] < 70 || cleanedPayload[1] > 75) return;

            foreach (var kv in _clients.ToArray())
            {
                var (id, client) = (kv.Key, kv.Value);
                if (!client.Connected)
                {
                    _clients.TryRemove(id, out _);
                    TryClose(client);
                    continue;
                }

                try
                {
                    var stream = client.GetStream();
                    await stream.WriteAsync(cleanedPayload, 0, cleanedPayload.Length, ct);
                    await stream.FlushAsync(ct);
                }
                catch
                {
                    _clients.TryRemove(id, out _);
                    TryClose(client);
                }
            }
        }
        finally
        {
            // Re-armar sólo si siguen habiendo oyentes
            if (!_clients.IsEmpty)
                _semaphoreSlim.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        StopServer();
        await Task.CompletedTask;
    }

    private async Task StartAsync(int port, CancellationToken ct = default)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var token = _cts.Token;

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        _logger.LogInformation("SIA TCP listening on tcp://0.0.0.0:{Port}/", port);

        try
        {
            while (!token.IsCancellationRequested)
            {
                var acceptTask = _listener.AcceptTcpClientAsync(token);
                TcpClient client;
                try
                {
                    client = await acceptTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    break;
                }

                _ = Task.Run(() => HandleClientAsync(client, token));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting SIA TCP server");
        }
    }

    private void MarkNegotiationVerified()
    {
        _semaphoreSlim.Release();
        _logger.LogInformation("SIA TCP negotiation verified.");
    }

    public static byte[] LogCleaner(string content)
    {
        var log = Regex.Match(content, LogDatePattern);
        if (!log.Success) return [];
        var logCleaned = Regex.Replace(content, LogDatePattern, "");
        return Convert.FromHexString(logCleaned);
    }

    // ==================== Ciclo de vida ====================
    private void StopServer()
    {
        try
        {
            _cts?.Cancel();
        }
        catch
        {
            /* ignore */
        }

        try
        {
            _listener?.Stop();
        }
        catch
        {
            /* ignore */
        }

        _listener = null;

        foreach (var cli in _clients.Values) TryClose(cli);
        _clients.Clear();

        // Vaciar/poner a 0 el semáforo
        try
        {
            while (_semaphoreSlim.CurrentCount > 0)
                _semaphoreSlim.Wait(0);
        }
        catch
        {
            /* ignore */
        }

        _logger.LogInformation("SIA TCP stopped.");
    }

    // ==================== Cliente y negociación ====================
    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        _logger.LogDebug("Client connected: {RemoteEndPoint}", client.Client.RemoteEndPoint);
        var negotiationStep = MessageNegotiationEnum.ComunicationStarted;
        var id = Guid.NewGuid();

        try
        {
            await using var stream = client.GetStream();
            stream.ReadTimeout = Timeout.Infinite;
            stream.WriteTimeout = Timeout.Infinite;

            while (client.Connected && !ct.IsCancellationRequested)
            {
                var frame = await ReadFrameAsync(stream, ct).ConfigureAwait(false);
                if (frame is null) break;

                var type = frame.Length > 1 ? frame[1] : -1;

                switch (negotiationStep)
                {
                    case MessageNegotiationEnum.ComunicationStarted:
                        if (type != (int)MessageNegotiationEnum.ComunicationStarted)
                        {
                            await SendErrAsync(stream, "Expected evento 13", ct);
                            return;
                        }

                        await SendAck18Async(stream, frame, ct);
                        negotiationStep = MessageNegotiationEnum.EventSuscription;
                        break;

                    case MessageNegotiationEnum.EventSuscription:
                        if (type != (int)MessageNegotiationEnum.EventSuscription)
                        {
                            await SendErrAsync(stream, "Expected evento 8", ct);
                            return;
                        }

                        await SendAck18Async(stream, frame, ct);
                        negotiationStep = MessageNegotiationEnum.ObjectSuscription;
                        break;

                    case MessageNegotiationEnum.ObjectSuscription:
                        if (type != (int)MessageNegotiationEnum.ObjectSuscription)
                        {
                            await SendErrAsync(stream, "Expected evento 30", ct);
                            return;
                        }

                        await SendAck18Async(stream, frame, ct);
                        negotiationStep = MessageNegotiationEnum.DataRequest;
                        break;

                    case MessageNegotiationEnum.DataRequest:
                        if (type != (int)MessageNegotiationEnum.DataRequest)
                        {
                            await SendErrAsync(stream, "Expected evento 17", ct);
                            return;
                        }

                        await SendAck18Async(stream, frame, ct);

                        // Registrar cliente como suscrito
                        _clients[id] = client;
                        MarkNegotiationVerified();

                        // A partir de aquí, mantenemos vivo leyendo para detectar cierre remoto
                        await KeepAliveAsync(id, client, stream, ct).ConfigureAwait(false);
                        return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            /* ignore */
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during SIA TCP negotiation");
        }
        finally
        {
            _clients.TryRemove(id, out _);
            TryClose(client);
            _logger.LogDebug("Client negotiation ended. Active: {Count}", _clients.Count);

            if (_clients.IsEmpty)
                try
                {
                    while (_semaphoreSlim.CurrentCount > 0)
                        _semaphoreSlim.Wait(0);
                }
                catch
                {
                    /* ignore */
                }
        }
    }

    private static async Task KeepAliveAsync(Guid _, TcpClient client, NetworkStream stream, CancellationToken ct)
    {
        // Leer para detectar cierre remoto; ignoramos payload
        try
        {
            var buffer = new byte[1];
            while (client.Connected && !ct.IsCancellationRequested)
            {
                // método no bloqueante de “latido”: peek de 0 bytes no existe en stream,
                // así que leemos “algo” mínimo con timeout infinito; si el cliente cierra, Read devuelve 0.
                var read = await stream.ReadAsync(buffer.AsMemory(0, 1), ct).ConfigureAwait(false);
                if (read == 0) break; // cierre remoto
            }
        }
        catch
        {
            /* ignore */
        }
    }

    // ==================== IO: framing y ACK ====================
    private static async Task<byte[]?> ReadFrameAsync(NetworkStream stream, CancellationToken ct)
    {
        // 1) Tamaño total en el primer byte
        var sizeBuf = new byte[1];
        var r = await ReadExactAsync(stream, sizeBuf, 0, 1, ct).ConfigureAwait(false);
        if (r == 0) return null; // cerrado limpio

        var size = (int)sizeBuf[0];
        if (size <= 0) throw new InvalidOperationException($"Tamaño de frame inválido: {size}.");

        // 2) Resto del frame
        var buf = new byte[size];
        buf[0] = sizeBuf[0];
        await ReadExactAsync(stream, buf, 1, size - 1, ct).ConfigureAwait(false);
        return buf;
    }

    private static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count,
        CancellationToken ct)
    {
        var total = 0;
        while (total < count)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(offset + total, count - total), ct).ConfigureAwait(false);
            if (n == 0) return total; // cerrado
            total += n;
        }

        return total;
    }

    private static byte[] BuildAckFrom(byte[] lastFrame)
    {
        // ACK fijo de 24 bytes (tipo=18, tamaño=24)
        var ack = new byte[24];

        // Por tu lógica previa de verificación:
        // frame[1] == tipo ; frame[0] == tamaño
        ack[0] = 24; // tamaño
        ack[1] = 18; // tipo

        // (Opcional) Copiar campos del frame recibido para eco/correlación
        var copyFrom = 2;
        var copyTo = 2;
        var toCopy = Math.Min(lastFrame.Length - copyFrom, ack.Length - copyTo);
        if (toCopy > 0)
            Buffer.BlockCopy(lastFrame, copyFrom, ack, copyTo, toCopy);

        return ack;
    }

    private static Task SendAck18Async(NetworkStream stream, byte[] lastFrame, CancellationToken ct)
    {
        var ack = BuildAckFrom(lastFrame);
        return stream.WriteAsync(ack, 0, ack.Length, ct); // <- sin AsTask()
    }

    private static Task SendErrAsync(NetworkStream stream, string msg, CancellationToken ct)
    {
        var bytes = Encoding.UTF8.GetBytes($"ERR:{msg}\n");
        return stream.WriteAsync(bytes, 0, bytes.Length, ct); // <- sin AsTask()
    }


    private static void TryClose(TcpClient client)
    {
        try
        {
            client.Client.Shutdown(SocketShutdown.Both);
        }
        catch
        {
            /* ignore */
        }

        try
        {
            client.Close();
        }
        catch
        {
            /* ignore */
        }

        try
        {
            client.Dispose();
        }
        catch
        {
            /* ignore */
        }
    }
}
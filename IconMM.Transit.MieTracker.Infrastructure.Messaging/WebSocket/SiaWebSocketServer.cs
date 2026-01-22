using System.Collections.Concurrent;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.RegularExpressions;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.WebSocket;

public class SiaWebSocketServer : ISiaWebSocketServer
{
    private const string LogDatePattern =
        @"^\d{4}-\d{2}-\d{2}\s\d{2}:\d{2}:\d{2}\.\d{3}\s[+-]\d{2}:\d{2}\s\[INF\]\s\[FRAME_LOG\]\s?";

    // Clientes activos tras negociar OK
    private readonly ConcurrentDictionary<Guid, System.Net.WebSockets.WebSocket> _clients = new();
    private readonly ILogger<SiaWebSocketServer> _logger;
    private readonly SemaphoreSlim _semaphoreSlim = new(0, 10);
    private HttpListener? _listener;

    public SiaWebSocketServer(ILogger<SiaWebSocketServer> logger)
    {
        _logger = logger;
    }

    // Alias para el caso de uso
    public Task StartSiaWebSocketServerAsync(int port, CancellationToken ct = default)
    {
        return StartAsync(port, ct);
    }

    public async Task PublishMessageAsync(string message, CancellationToken ct = default)
    {
        await _semaphoreSlim.WaitAsync(ct);
        try
        {
            // si al despertar ya no hay clientes, no publicamos
            if (_clients.IsEmpty)
                return;

            var cleanedPayload = LogCleaner(message);
            if (cleanedPayload.Length < 2)
                return;

            // tipo permitido
            if (cleanedPayload[1] < 70 || cleanedPayload[1] > 75)
                return;

            foreach (var kv in _clients.ToArray())
            {
                var (id, ws) = (kv.Key, kv.Value);
                if (ws.State != WebSocketState.Open)
                {
                    _clients.TryRemove(id, out _);
                    continue;
                }

                try
                {
                    await ws.SendAsync(
                        cleanedPayload,
                        WebSocketMessageType.Text, // usa Binary si envías bytes arbitrarios
                        true,
                        ct
                    ).ConfigureAwait(false);
                }
                catch
                {
                    _clients.TryRemove(id, out _);
                    TryClose(ws);
                }
            }
        }
        finally
        {
            // IMPORTANTE: solo rearmar si siguen habiendo oyentes
            if (!_clients.IsEmpty)
                _semaphoreSlim.Release();
        }
    }

    public void StopServer()
    {
        try
        {
            _listener?.Stop();
            _listener?.Close();
        }
        catch
        {
            /* ignore */
        }

        _listener = null;

        foreach (var ws in _clients.Values) TryClose(ws);
        _clients.Clear();

        _logger.LogInformation("SIA WS stopped.");
    }

    public async ValueTask DisposeAsync()
    {
        StopServer();
        await Task.CompletedTask;
    }

    private async Task StartAsync(int port, CancellationToken ct = default)
    {
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{port}/");
        _listener.Start();
        _logger.LogInformation("SIA WS listening on ws://localhost:{Port}/", port);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                HttpListenerContext ctx;
                try
                {
                    ctx = await _listener.GetContextAsync().ConfigureAwait(false);
                }
                catch (HttpListenerException) when (ct.IsCancellationRequested)
                {
                    break;
                }

                if (!ctx.Request.IsWebSocketRequest)
                {
                    ctx.Response.StatusCode = 400;
                    ctx.Response.Close();
                    continue;
                }

                var ws = (await ctx.AcceptWebSocketAsync(null).ConfigureAwait(false)).WebSocket;
                _ = Task.Run(() => HandleClientAsync(ws, ct));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting SIA WS server");
        }
    }

    private void MarkNegotiationVerified()
    {
        _semaphoreSlim.Release();
        _logger.LogInformation("SIA WS negotiation verified.");
    }

    public static byte[] LogCleaner(string content)
    {
        var log = Regex.Match(content, LogDatePattern);

        if (!log.Success) return [];
        var logCleaned = Regex.Replace(content, LogDatePattern, "");

        return Convert.FromHexString(logCleaned);
    }

    private async Task HandleClientAsync(System.Net.WebSockets.WebSocket ws, CancellationToken ct)
    {
        _logger.LogDebug("Client connected");
        var buffer = new byte[1024];
        var negotiationStep = MessageNegotiationEnum.ComunicationStarted;

        try
        {
            while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
            {
                var frame = await ReceiveFullAsync(ws, buffer, ct).ConfigureAwait(false);
                if (frame is null) break;
                var type = frame.Length > 0 ? frame[1] : -1;

                switch (negotiationStep)
                {
                    case MessageNegotiationEnum.ComunicationStarted:
                        if (type != (int)MessageNegotiationEnum.ComunicationStarted)
                        {
                            await SendErrAsync(ws, "Expected  evento 13", ct);
                            return;
                        }

                        await SendAck18Async(ws, frame, ct);
                        negotiationStep = MessageNegotiationEnum.EventSuscription;
                        break;

                    case MessageNegotiationEnum.EventSuscription:
                        if (type != (int)MessageNegotiationEnum.EventSuscription)
                        {
                            await SendErrAsync(ws, "Expected evento 8", ct);
                            return;
                        }

                        await SendAck18Async(ws, frame, ct);
                        negotiationStep = MessageNegotiationEnum.ObjectSuscription;
                        break;

                    case MessageNegotiationEnum.ObjectSuscription:
                        if (type != (int)MessageNegotiationEnum.ObjectSuscription)
                        {
                            await SendErrAsync(ws, "Expected evento 30", ct);
                            return;
                        }

                        await SendAck18Async(ws, frame, ct);
                        negotiationStep = MessageNegotiationEnum.DataRequest;
                        break;

                    case MessageNegotiationEnum.DataRequest:
                        if (type != (int)MessageNegotiationEnum.DataRequest)
                        {
                            await SendErrAsync(ws, "Expected evento 17", ct);
                            return;
                        }

                        await SendAck18Async(ws, frame, ct);
                        RegisterClient(ws, ct);
                        MarkNegotiationVerified();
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
            _logger.LogError(ex, "Error during SIA negotiation");
            TryClose(ws);
        }
        finally
        {
            _logger.LogDebug("Client negotiation ended");
        }
    }

    private void RegisterClient(System.Net.WebSockets.WebSocket ws, CancellationToken ct)
    {
        var id = Guid.NewGuid();
        _clients[id] = ws;

        _ = Task.Run(() => KeepAliveAsync(id, ws, ct));
    }

    private async Task KeepAliveAsync(Guid id, System.Net.WebSockets.WebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[256];
        try
        {
            // Leer para detectar cierre remoto; ignoramos payload
            while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
            {
                var r = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct).ConfigureAwait(false);
                if (r.MessageType == WebSocketMessageType.Close) break;
            }
        }
        catch
        {
            /* ignore */
        }
        finally
        {
            _clients.TryRemove(id, out _);
            TryClose(ws);
            _logger.LogDebug("Client removed. Active: {Count}", _clients.Count);

            // Si ya no queda nadie, bloquea de nuevo el envío (semáforo a 0)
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

    // ==================== Helpers ====================
    private static async Task<byte[]?> ReceiveFullAsync(System.Net.WebSockets.WebSocket ws, byte[] buffer,
        CancellationToken ct)
    {
        var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct).ConfigureAwait(false);
        if (result.MessageType == WebSocketMessageType.Close) return null;
        if (result.Count == 0) return Array.Empty<byte>();

        using var ms = new MemoryStream();
        ms.Write(buffer, 0, result.Count);

        while (!result.EndOfMessage)
        {
            result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct).ConfigureAwait(false);
            if (result.MessageType == WebSocketMessageType.Close) return null;
            ms.Write(buffer, 0, result.Count);
        }

        return ms.ToArray();
    }

    private static byte[] BuildAckFrom(byte[] lastFrame)
    {
        // ACK fijo de 24 bytes
        var ack = new byte[24];

        // Tipo = 18 (ACK)
        ack[0] = 18; // 0x12

        // Tamaño = 24 (tu validador lo espera)
        ack[1] = 24; // 0x18

        // (Opcional) Copiar campos del frame recibido para eco/correlación
        // Si tu protocolo define, por ejemplo, IDs a partir del byte 2:
        var copyFrom = 2;
        var copyTo = 2;
        var toCopy = Math.Min(lastFrame.Length - copyFrom, ack.Length - copyTo);
        if (toCopy > 0)
            Buffer.BlockCopy(lastFrame, copyFrom, ack, copyTo, toCopy);
        return ack;
    }

    private static Task SendAck18Async(System.Net.WebSockets.WebSocket ws, byte[] lastFrame, CancellationToken ct)
    {
        var ack = BuildAckFrom(lastFrame);
        return ws.SendAsync(new ArraySegment<byte>(ack), WebSocketMessageType.Binary, true, ct);
    }

    private static Task SendErrAsync(System.Net.WebSockets.WebSocket ws, string msg, CancellationToken _)
    {
        var bytes = Encoding.UTF8.GetBytes($"ERR:{msg}");
        return ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    private static void TryClose(System.Net.WebSockets.WebSocket ws)
    {
        try
        {
            if (ws.State == WebSocketState.Open)
                ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None).GetAwaiter()
                    .GetResult();
        }
        catch
        {
            /* ignore */
        }

        try
        {
            ws.Dispose();
        }
        catch
        {
            /* ignore */
        }
    }
}
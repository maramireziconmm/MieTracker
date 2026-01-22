using System.Net.Sockets;
using System.Text;
using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Utils;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Tcp;

public class SiaTcpClient : ISiaTcpClient
{
    // Backoff exponencial con cap y jitter ±20%
    private static readonly TimeSpan[] DefaultBackoff =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(2),
        TimeSpan.FromSeconds(4),
        TimeSpan.FromSeconds(8),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30)
    ];

    private readonly ILogger _auditLogger;

    // Estado por conexión
    private readonly List<MieTcpConnectionStateDto> _connections = [];

    private readonly Random _jitter = new();
    private readonly ILogger<SiaTcpClient> _logger;
    private readonly Lock _sync = new();
    private readonly ChannelWriter<FrameEntity?> _writer;

    // ACK per-message (compartido por conexión activa al enviar)
    private TaskCompletionSource<bool>? _waitingAck;

    public SiaTcpClient(ChannelWriter<FrameEntity?> writer, ILogger<SiaTcpClient> logger, ILoggerFactory loggerFactory)
    {
        _writer = writer;
        _logger = logger;
        _auditLogger = loggerFactory.CreateLogger("Audit");
    }

    public async Task ConnectAsync(MieEntity entity)
    {
        var cfgJson = entity.Settings[Setting.ConnectorConfiguration];
        var cfg = JsonConvert.DeserializeObject<MessagingConfigDto>(cfgJson);
        if (cfg?.Uris is null)
        {
            _logger.LogWarning("SIA TCP configuration is empty");
            return;
        }

        // Abrimos una conexión por URI
        foreach (var uri in cfg.Uris) _ = ConnectOneAsync(uri, cfg.Sender, cfg.Receiver, cfg.Events, entity);

        await Task.CompletedTask;
    }

    public async Task PublishAsync(string configurationObject, string message, string mieId = "",
        bool isForTopMaster = false)
    {
        // Ejemplo: envía un frame binario generado desde tu EventGenerator según "configurationObject"
        // Aquí usaremos el primer canal activo
        var bytes = Encoding.UTF8.GetBytes(message); // reemplaza por tu EventGenerator
        var conn = GetAnyOpenConnection();
        if (conn is null) throw new InvalidOperationException("There's no TCP connections online.");

        await SendAndWaitAckAsync(bytes, conn.Stream!, conn.Cts.Token);
    }

    private static TimeSpan WithJitter(TimeSpan baseDelay, Random rnd, double pct = 0.20)
    {
        var delta = baseDelay.TotalMilliseconds * pct;
        var jitterMs = (int)(rnd.NextDouble() * 2 * delta - delta); // [-pct,+pct]
        var ms = Math.Max(0, baseDelay.TotalMilliseconds + jitterMs);
        return TimeSpan.FromMilliseconds(ms);
    }

    public async Task DisconnectAsync()
    {
        List<MieTcpConnectionStateDto> snapshot;
        lock (_sync)
        {
            snapshot = _connections.ToList();
        }

        foreach (var c in snapshot)
            try
            {
                await c.Cts.CancelAsync();
                c.Stream?.Close();
                c.Client?.Close();
            }
            catch
            {
                /* noop */
            }

        await Task.WhenAll(snapshot.Select(s => s.Runner ?? Task.CompletedTask));
        lock (_sync)
        {
            _connections.Clear();
        }
    }

    // ==================== Núcleo TCP ====================

    private async Task ConnectOneAsync(string uri, string siaSender, string siaReceiver, int[] events,
        MieEntity mieEntity)
    {
        var (host, port) = ParseHostPort(uri);
        var state = new MieTcpConnectionStateDto(uri);
        lock (_sync)
        {
            _connections.Add(state);
        }

        state.Cts = new CancellationTokenSource();
        var token = state.Cts.Token;

        var attempt = 0;

        while (!token.IsCancellationRequested)
        {
            try
            {
                state.Client = new TcpClient(host, port);

                _logger.LogInformation("Connected to {Uri} (attempt {Attempt})", uri, attempt);
                state.Stream = state.Client.GetStream();

                // Negociación SIA por stream
                await SiaNegotiateConnectionAsync_Stream(state.Stream, siaSender, siaReceiver, events, state.Cts.Token);

                _logger.LogInformation("Connection established to {Uri}.", uri);

                // Bucle de recepción
                await ReceiveLoopAsync(state, mieEntity, events);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                break; // parada solicitada
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error connecting to {Uri}.", uri);
            }
            finally
            {
                await SafeCloseAsync(state);
            }

            // 3) Backoff antes del reintento
            var idx = Math.Min(attempt, DefaultBackoff.Length - 1);
            var delay = WithJitter(DefaultBackoff[idx], _jitter);
            attempt++;

            _logger.LogInformation("Trying again to {Uri} in {Delay}...", uri, delay);
            try
            {
                await Task.Delay(delay, token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task ReceiveLoopAsync(MieTcpConnectionStateDto state, MieEntity mieEntity, int[] events)
    {
        var stream = state.Stream!;
        var token = state.Cts.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                var frame = await ReadFrameAsync(stream, token);
                if (frame is null) continue;

                // ¿Es ACK?
                if (VerifyAck(frame))
                {
                    _waitingAck?.TrySetResult(true);
                    continue;
                }

                if (!events.Contains(frame![1]))
                {
                    _logger.LogWarning("Frame type {Type} invalid, skipping...", frame[1]);
                    continue;
                }

                _auditLogger.LogInformation("[RAW_RAME] {Frame}", Encoding.ASCII.GetString(frame));

                // Si no es ACK, es un frame de datos → envía al dominio/canal/evento
                var frameEntity = new FrameEntity
                {
                    Content = Encoding.ASCII.GetString(frame),
                    MieId = mieEntity.Id,
                    ClientName = Enum.TryParse<ClientName>(mieEntity.Settings[Setting.ClientName],
                        true,
                        out var clientName)
                        ? clientName
                        : ClientName.Unknown
                };

                await _writer.WriteAsync(frameEntity, token);
                _logger.LogInformation("Sia frame received ({Type})", frame[1]);
                _auditLogger.LogInformation("[DOMAIN_FRAME] {Frame}", JsonConvert.SerializeObject(frameEntity));
            }
        }
        catch (OperationCanceledException)
        {
            /* cierre normal */
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in ReceiveLoop {Uri}.", state.Uri);
        }
    }

    // =============== Negociación SIA via Stream ===============

    private async Task SiaNegotiateConnectionAsync_Stream(
        NetworkStream stream, string siaSender, string siaReceiver, int[] events, CancellationToken ct)
    {
        _logger.LogInformation("Starting communication | Sender {Sender} | Receiver {Receiver}", siaSender, siaReceiver);
        var start = EventGenerator.StartCommunicationMessage(siaSender, siaReceiver);
        _logger.LogInformation("Start send: {Message}", Convert.ToBase64String(start));
        await SendAndWaitAckAsync(start, stream, ct);

        _logger.LogInformation("Starting subscription to events");
        var subEvents = EventGenerator.MieSubscriptionEventMessage(siaSender, siaReceiver, events);
        _logger.LogInformation("SubEvents: {Message}", Convert.ToBase64String(subEvents));
        await SendAndWaitAckAsync(subEvents, stream, ct);

        _logger.LogInformation("Starting subscription to objects");
        var subObjects = EventGenerator.SiaSubscriptionObjectMessage(siaSender, siaReceiver, "17000");
        _logger.LogInformation("SubObj: {Message}", Convert.ToBase64String(subObjects));
        await SendAndWaitAckAsync(subObjects, stream, ct);

        _logger.LogInformation("Starting subscription to data");
        var dataReq = EventGenerator.DataRequestMessage(siaSender, siaReceiver, 1);
        _logger.LogInformation("DataReq send: {Message}", Convert.ToBase64String(dataReq));
        await SendAndWaitAckAsync(dataReq, stream, ct);
    }

    private async Task SendAndWaitAckAsync(byte[] message, NetworkStream stream, CancellationToken ct)
    {
        await stream.WriteAsync(message, ct);

        // 2) Espera del ACK con timeout enlazado
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(30)); // SLA

        while (true)
        {
            var sizePrefix = new byte[26];

            var bytesRead = await stream.ReadAsync(sizePrefix, cts.Token);
            if (bytesRead < sizePrefix.Length)
            {
                _logger.LogError("Error while receiving confirmation message, bytesRead length {0}", bytesRead);
                return;
            }

            // 5) Verificar ACK
            if (VerifyAck(sizePrefix)) return; // listo
        }
    }

    // =============== Lectura de frames ===============

    private static async Task<byte[]?> ReadFrameAsync(NetworkStream stream, CancellationToken ct)
    {
        // Lee el primer byte (tamaño total del frame)
        var sizeBuf = new byte[1];
        var read = await ReadExactAsync(stream, sizeBuf, 0, 1, ct);
        if (read == 0) return null; // stream cerrado limpio

        var size = (int)sizeBuf[0];
        if (size <= 0) return null;

        var buf = new byte[size];
        buf[0] = sizeBuf[0];
        // Lee el resto
        await ReadExactAsync(stream, buf, 1, size - 1, ct);
        return buf;
    }

    private static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count,
        CancellationToken ct)
    {
        var total = 0;
        while (total < count)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(offset + total, count - total), ct);
            if (n == 0) return total; // cerrado
            total += n;
        }

        return total;
    }

    // =============== ACK / Mapping ===============

    private static bool VerifyAck(byte[] frame)
    {
        var type = AckValidator.FrameType(frame);
        var size = AckValidator.FrameSize(frame);
        return (EventType)type == EventType.FRAME_SIA_ACK && size == 24;
    }

    // =============== Utilidades ===============

    private static (string host, int port) ParseHostPort(string uri)
    {
        // Admite "tcp://host:puerto" o "host:puerto"
        if (uri.StartsWith("tcp://", StringComparison.OrdinalIgnoreCase))
            uri = uri.Substring("tcp://".Length);

        var parts = uri.Split(':', 2);
        if (parts.Length != 2 || !int.TryParse(parts[1], out var port))
            throw new ArgumentException($"URI TCP inválida: {uri}");
        return (parts[0], port);
    }

    private MieTcpConnectionStateDto? GetAnyOpenConnection()
    {
        lock (_sync)
        {
            return _connections.FirstOrDefault(c =>
                c.Client is { Connected: true } && c.Stream is { CanWrite: true, CanRead: true });
        }
    }

    private async Task SafeCloseAsync(MieTcpConnectionStateDto state)
    {
        // NO cancelar state.Cts aquí (esto dispararía IsCancellationRequested=true)
        try
        {
            state.Stream?.Close();
        }
        catch
        {
            // ignored
        }

        try
        {
            state.Client?.Close();
        }
        catch
        {
            // ignored
        }

        state.Stream = null;
        state.Client = null;

        _logger.LogInformation("Connection closed {Uri}.", state.Uri);
        await Task.CompletedTask;
    }
}
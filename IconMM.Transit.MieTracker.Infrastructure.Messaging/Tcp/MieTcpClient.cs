using System.Net;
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

public class MieTcpClient : IMieTcpClient
{
    // Lee exactamente 'count' bytes (en chunks de 255). False si remoto cerró antes.
    private const int MaxChunk = 255;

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
    private readonly ILogger<MieTcpClient> _logger;
    private readonly Lock _sync = new();
    private readonly ChannelWriter<FrameEntity?> _writer;

    // ACK per-message (compartido por conexión activa al enviar)
    private TaskCompletionSource<bool>? _waitingAck;

    public MieTcpClient(ChannelWriter<FrameEntity?> writer, ILogger<MieTcpClient> logger, ILoggerFactory loggerFactory)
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
            _logger.LogWarning("Mie TCP configuration is empty");
            return;
        }

        // Abrimos una conexión por URI
        foreach (var uri in cfg.Uris)
            _ = ConnectOneAsync(uri, cfg.Sender, cfg.Receiver, cfg.Events, cfg.Objects, entity);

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

    // ==================== Núcleo TCP ====================

    private async Task ConnectOneAsync(string uri, string sender, string receiver, int[] events,
        MieObjectDto[] objects, MieEntity mieEntity)
    {
        var (host, port) = ParseHostPort(uri);
        var state = new MieTcpConnectionStateDto(uri)
        {
            Cts = new CancellationTokenSource()
        };

        var token = state.Cts.Token;

        var attempt = 0;

        while (!token.IsCancellationRequested)
        {
            try
            {
                state.Client = new TcpClient(host, port);
                state.Stream = state.Client.GetStream();

                // Log del endpoint local y remoto (incluye el puerto local que quieres ver)
                LogTcpEndpoints(state.Client, uri, attempt);

                _logger.LogInformation("Connected to {Uri} (attempt {Attempt})", uri, attempt);

                // Negociación SIA por stream
                await MieNegotiateConnectionAsync_Stream(state.Stream, sender, receiver, events, objects,
                    state.Cts.Token);

                _logger.LogInformation("Connection established to {Uri}.", uri);

                lock (_sync)
                {
                    _connections.Add(new MieTcpConnectionStateDto
                    {
                        Uri = uri,
                        Client = state.Client,
                        Stream = state.Stream,
                        Cts = state.Cts,
                        Runner = state.Runner,
                        WaitingAck = state.WaitingAck
                    });
                }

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

    // Helper robusto para loguear puertos y direcciones (IPv4/IPv6)
    private void LogTcpEndpoints(TcpClient client, string uri, int attempt)
    {
        try
        {
            var sock = client.Client;

            if (sock is { LocalEndPoint: IPEndPoint local, RemoteEndPoint: IPEndPoint remote })
                _logger.LogInformation(
                    "Connected to {Uri} (attempt {Attempt}). Local {LocalAddr}:{LocalPort} → Remote {RemoteAddr}:{RemotePort}",
                    uri,
                    attempt,
                    local.Address, local.Port,
                    remote.Address, remote.Port
                );
            else
                _logger.LogInformation(
                    "Connected to {Uri} (attempt {Attempt}). Endpoints unavailable (sock={HasSock})",
                    uri,
                    attempt,
                    sock is not null
                );
        }
        catch (ObjectDisposedException)
        {
            _logger.LogWarning("Socket disposed before logging endpoints for {Uri}.", uri);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to log TCP endpoints for {Uri}.", uri);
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
                var frame = await ReadOneMessageByEventAsync(stream, token) ?? [];
                if (frame.Length == 0) continue;

                // ¿Es ACK?
                if (VerifyAck(frame))
                {
                    _waitingAck?.TrySetResult(true);
                    continue;
                }

                if (frame[1] == 7)
                {
                    var mieBack = Encoding.ASCII.GetString(frame[2..6]); // Emisor del frame recibido
                    var seeBack = Encoding.ASCII.GetString(frame[6..10]); // Destinatario del frame recibido

                    var seqBack = (ushort)(frame[24] | (frame[25] << 8));

                    // Nosotros contestamos: sender = "nosotros" (SEE), receiver = "ellos" (MIE)
                    var ackBack = EventGenerator.MieAckMessage(seeBack, mieBack, seqBack);
                    await stream.WriteAsync(ackBack, token);

                    _logger.LogInformation("Heartbeat received for MIE {Mie}, SEE {See}. Sent ACK back.",
                        mieBack, seeBack);
                    continue;
                }

                _auditLogger.LogInformation("[RAW_RAME] {Frame}", Convert.ToHexString(frame));

                if (!events.Contains(frame[1]))
                {
                    _logger.LogWarning("Frame type {Type} invalid, skipping...", frame[1]);
                    continue;
                }

                // Si no es ACK, es un frame de datos → envía al dominio/canal/evento
                var frameEntity = new FrameEntity
                {
                    Content = Convert.ToBase64String(frame),
                    MieId = mieEntity.Id,
                    ClientName = Enum.TryParse<ClientName>(mieEntity.Settings[Setting.ClientName],
                        true,
                        out var clientName)
                        ? clientName
                        : ClientName.Unknown
                };

                await _writer.WriteAsync(frameEntity, token);

                var len = frame[0];
                var evt = frame[1];

                var mie = Encoding.ASCII.GetString(frame[2..6]); // 4
                var see = Encoding.ASCII.GetString(frame[6..10]); // 4
                var date = Encoding.ASCII.GetString(frame[10..24]); // 14

                // Secuencia (2 bytes LSB-first) [24..26]
                var seq = (ushort)(frame[24] | (frame[25] << 8));
                var tn = Encoding.ASCII.GetString(frame[26..31]); // 5
                var stn = Encoding.ASCII.GetString(frame[31..34]); // 3
                var obj = Encoding.ASCII.GetString(frame[34..40]); // 6

                // DIR = último byte del payload
                var dirRaw = frame[40];
                if (!TryParseDir(dirRaw, out var dir, out var meaning))
                {
                    _logger.LogWarning($"DIR inválido: {meaning}");
                    continue;
                }

                _logger.LogInformation("Mie frame received (Type {Type})", frame[1]);

                _logger.LogDebug($"""
                                  Len: {len}  Event: {evt}
                                  MIE: {mie}  SEE: {see}  Date: {date}  Seq: {seq}
                                  TN: {tn}  STN: {stn}  OBJ: {obj}
                                  DIR raw=0x{dirRaw:X2} => {dir} ({meaning})
                                  """);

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

    private bool TryParseDir(byte dirRaw, out Direction dir, out string meaning)
    {
        switch (dirRaw)
        {
            case 0x30:
                dir = Direction.Left;
                meaning = "0 (ASCII) → derecha → izquierda";
                return true; // '0'
            case 0x31:
                dir = Direction.Right;
                meaning = "1 (ASCII) → izquierda → derecha";
                return true; // '1'
            case 0x00:
                dir = Direction.Left;
                meaning = "0x00 (bin) → derecha → izquierda";
                return true; // bin 0
            case 0x01:
                dir = Direction.Right;
                meaning = "0x01 (bin) → izquierda → derecha";
                return true; // bin 1
            default:
                dir = default;
                meaning = $"0x{dirRaw:X2} (desconocido)";
                return false;
        }
    }

    // =============== Negociación MIE via Stream ===============

    private async Task MieNegotiateConnectionAsync_Stream(
        NetworkStream stream, string sender, string receiver, int[] events, MieObjectDto[] objects,
        CancellationToken ct)
    {
        // Starting comunication
        _logger.LogInformation("Starting communication: sender {Sender}, receiver {Receiver}", sender, receiver);
        var start = EventGenerator.StartCommunicationMessage(sender, receiver);
        _logger.LogInformation("Start send: {Message}", Convert.ToBase64String(start));

        await SendAndWaitAckAsync(start, stream, ct);

        // Subscription to events
        _logger.LogInformation("Starting subscription to events");
        var subEvents = EventGenerator.MieSubscriptionEventMessage(sender, receiver, events);
        _logger.LogInformation("Message subscription to events: {Message}", Convert.ToBase64String(subEvents));

        await SendAndWaitAckAsync(subEvents, stream, ct);

        // Subscription to objects
        _logger.LogInformation("Starting subscription to objects");

        var objectsSubscriptionMessage = EventGenerator.MieSubscriptionMessage(sender, receiver, [..objects]);
        _logger.LogInformation("Subscribing to {Count} objects", objects.Length);

        foreach (var obj in objectsSubscriptionMessage)
        {
            await SendAndWaitAckAsync(obj, stream, ct);
            _logger.LogInformation("Message subscription to object: {Message}", Convert.ToBase64String(obj));
        }

        // Subscription to data
        _logger.LogInformation("Starting subscription to data");
        var dataReq = EventGenerator.DataRequestMessage(sender, receiver, 1);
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

    // =============== Lectura de un único mensaje MIE (bloqueante hasta completar) ===============
    // Lee un único mensaje: [LEN][EVENT][payload esperado].
    // Usa tabla por EVENT para longitudes fijas; si no hay entrada, usa LEN.
    // Devuelve null si el remoto cierra antes de completar.
    private static async Task<byte[]?> ReadOneMessageByEventAsync(NetworkStream stream, CancellationToken ct)
    {
        // 1) LEN + EVENT
        var head = new byte[2];
        if (!await ReadExactAsync(stream, head, 0, 2, ct)) return null;

        int lenFromWire = head[0];
        var evt = head[1];

        // 2) Longitud esperada por EVENT (payload), o LEN si es variable
        var expectedPayload = evt switch
        {
            // Fijos 39
            1 or 2 or 4 or 5 or 6 => 39, // Entr./Sal./CV/Itinerario con TN (DIR al final)
            // Fijos 24
            12 or 13 or 19 => 24, // Ping/PTD/Inicio/Watchdog
            // Fijos 38
            20 => 38, // Rebase señal no permisiva
            // Fijos 33
            21 or 22 or 25 => 33, // Fusión roja / Pérd. comprob. aguja / Alarma general OBJ
            // Fijos 27
            26 or 27 or 28 or 29 => 27, // Falta energía / Local / Enclavamiento / Arranque
            // Fijos 74
            34 or 35 => 74, // Orden / Control zonas
            // Variables (se usa LEN del cable, máx 255)
            8 or 30 or 31 or 33 => lenFromWire,
            _ => lenFromWire
        };

        // 3) Leer payload esperado
        var frame = new byte[2 + expectedPayload]; // incluye LEN y EVENT
        frame[0] = head[0];
        frame[1] = head[1];

        if (!await ReadExactAsync(stream, frame, 2, expectedPayload, ct)) return null;

        return frame;
    }

    private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, int offset, int count,
        CancellationToken ct)
    {
        var total = 0;
        var chunk = new byte[MaxChunk];
        while (total < count)
        {
            var ask = Math.Min(MaxChunk, count - total);
            var n = await stream.ReadAsync(chunk.AsMemory(0, ask), ct);
            if (n == 0) return false;
            Buffer.BlockCopy(chunk, 0, buffer, offset + total, n);
            total += n;
        }

        return true;
    }


    // =============== ACK / Mapping ===============

    private static bool VerifyAck(byte[] frame)
    {
        var type = AckValidator.FrameType(frame);
        return (EventType)type == EventType.FRAME_SIA_ACK;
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
                c is { Client: { Connected: true }, Stream: { CanWrite: true, CanRead: true } });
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
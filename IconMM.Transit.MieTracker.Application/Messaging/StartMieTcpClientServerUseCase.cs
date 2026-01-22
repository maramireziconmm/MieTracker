using System.Globalization;
using System.Text;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Messaging;

public class StartMieTcpClientServerUseCase : IStartMieTcpClientServerUseCase
{
    // ================== CONFIG "A MANO" ==================
    // Tipo de envío: "RealTime" o "Sequential"
    private const string Mode = "Sequential";

    // Desde cuándo coger tramas:
    //  - "Now"      -> desde la hora actual del sistema
    //  - "Specific" -> desde la hora fija StartAtTimeOfDay
    private const string StartFrom = "Now";

    // Hora fija de inicio (solo se usa si StartFrom == "Specific")
    // Ejemplo: new TimeSpan(10, 30, 00) => 10:30:00
    private static readonly TimeSpan StartAtTimeOfDay = new(13, 28, 30);
    private readonly string _fakeDataPath;
    private readonly ILogger<StartMieTcpClientServerUseCase> _logger;
    private readonly IMieTcpServer _mieTcpServer;

    // Delay entre tramas en modo "Sequential"
    private readonly TimeSpan _sequentialDelay;
    // ====================================================

    public StartMieTcpClientServerUseCase(
        IConfiguration config,
        ILogger<StartMieTcpClientServerUseCase> logger,
        IMieTcpServer mieTcpServer)
    {
        _logger = logger;
        _mieTcpServer = mieTcpServer;
        _fakeDataPath = config["FakeDataPath"]!;

        _sequentialDelay = TimeSpan.FromSeconds(0.1);

        _logger.LogInformation(
            "MIE replay mode: {Mode}, SequentialDelay={Delay}ms, StartFrom={StartFrom}, StartAt={StartAt}",
            Mode,
            _sequentialDelay.TotalMilliseconds,
            StartFrom,
            StartAtTimeOfDay);
    }

    public async Task ExecuteAsync()
    {
        // 1) Obtenemos todos los ficheros de forma directa (sin duplicar)
        var allFiles = Directory
            .GetFiles(_fakeDataPath, "*", SearchOption.AllDirectories)
            .ToList();

        if (allFiles.Count == 0)
        {
            _logger.LogWarning("No files found in the specified path");
            return;
        }

        // 2) Arrancamos el servidor TCP en background
        _ = Task.Run(() => _mieTcpServer.StartMieTcpServerAsync(4047));

        var processedFiles = 0;

        // Lista de tramas programadas con su hora MIE
        var scheduledFrames = new List<ScheduledFrame>();

        foreach (var file in allFiles)
        {
            _logger.LogInformation("Processing log file {File}", file);

            foreach (var line in File.ReadLines(file, Encoding.Latin1))
            foreach (var frame in ExtractFramesFromLogLine(line))
                if (TryGetFrameEventTime(frame, out var eventTime))
                    // Nos quedamos solo con la hora del día
                    scheduledFrames.Add(new ScheduledFrame(eventTime.TimeOfDay, frame));
                else
                    _logger.LogWarning(
                        "Frame without valid event time. It will not be scheduled. Raw HEX: {Hex}",
                        BytesToHex(frame));

            processedFiles++;
        }

        if (scheduledFrames.Count == 0)
        {
            _logger.LogWarning("No frames with valid event time were found to schedule.");
            return;
        }

        _logger.LogInformation(
            "Finished processing {ProcessedFiles} files. Total frames extracted with valid time: {FramesCount}.",
            processedFiles,
            scheduledFrames.Count);

        // 3) Elegimos lógica según el modo (string)
        if (Mode == "RealTime") await ReplayInRealTimeAsync(scheduledFrames);

        // "Sequential"
        await ReplaySequentialAsync(scheduledFrames);
    }

    // ========= MODO REAL TIME (en función de la hora actual / específica) =========

    private async Task ReplayInRealTimeAsync(List<ScheduledFrame> scheduledFrames)
    {
        var now = DateTime.Now;
        var nowTime = now.TimeOfDay;

        if (StartFrom == "Now")
        {
            // --- Caso 1: RealTime desde la hora actual del sistema ---
            var futureFrames = scheduledFrames
                .Where(f => f.TimeOfDay >= nowTime)
                .OrderBy(f => f.TimeOfDay)
                .ToList();

            if (futureFrames.Count == 0)
            {
                _logger.LogWarning(
                    "All frames event time-of-day are in the past. No frames scheduled for RealTime mode. Current time={NowTime}",
                    nowTime);
                return;
            }

            _logger.LogInformation(
                "RealTime replay (StartFrom=Now): scheduling {Count} frames from time-of-day {Start} to {End}, current time={NowTime}",
                futureFrames.Count,
                futureFrames.First().TimeOfDay,
                futureFrames.Last().TimeOfDay,
                nowTime);

            foreach (var sf in futureFrames)
            {
                // Momento objetivo "hoy a HH:mm:ss"
                var targetTime = DateTime.Today.Add(sf.TimeOfDay);

                // Si ya hemos pasado de esa hora, no esperamos (se envía inmediatamente)
                var delay = targetTime - DateTime.Now;
                if (delay > TimeSpan.Zero)
                {
                    _logger.LogInformation(
                        "Waiting {Delay} before sending frame scheduled at {TargetTimeOfDay}",
                        delay,
                        sf.TimeOfDay);

                    await Task.Delay(delay);
                }

                LogFrameHumanReadable(sf.Frame);
                await _mieTcpServer.SendFrameAsync(sf.Frame);
            }

            _logger.LogInformation(
                "RealTime scheduling finished (StartFrom=Now). Sent {Count} frames between times {Start} and {End}.",
                futureFrames.Count,
                futureFrames.First().TimeOfDay,
                futureFrames.Last().TimeOfDay);
        }
        else // StartFrom == "Specific"
        {
            // --- Caso 2: RealTime desde una hora específica de log, pero empezando YA ---
            var slice = scheduledFrames
                .Where(f => f.TimeOfDay >= StartAtTimeOfDay)
                .OrderBy(f => f.TimeOfDay)
                .ToList();

            if (slice.Count == 0)
            {
                _logger.LogWarning(
                    "RealTime replay (StartFrom=Specific): no frames found with TimeOfDay >= {StartAt}. Current time={NowTime}",
                    StartAtTimeOfDay,
                    nowTime);
                return;
            }

            _logger.LogInformation(
                "RealTime replay (StartFrom=Specific): scheduling {Count} frames from time-of-day {Start} to {End}, sliceStart={SliceStart}, current time={NowTime}",
                slice.Count,
                slice.First().TimeOfDay,
                slice.Last().TimeOfDay,
                StartAtTimeOfDay,
                nowTime);

            // Baseline de tiempo del log (primer evento de la franja)
            var logBaseTime = slice.First().TimeOfDay;
            // Baseline de reloj real: empezamos ahora
            var wallClockBase = DateTime.Now;

            foreach (var sf in slice)
            {
                // Tiempo "teórico" en el log desde el inicio de la franja
                var logElapsed = sf.TimeOfDay - logBaseTime;
                // Tiempo real ya transcurrido desde que empezamos la reproducción
                var realElapsed = DateTime.Now - wallClockBase;
                // Diferencia: lo que aún falta para respetar el reescalado "tiempo real"
                var remaining = logElapsed - realElapsed;

                if (remaining > TimeSpan.Zero)
                {
                    _logger.LogInformation(
                        "Waiting {Delay} before sending frame (StartFrom=Specific) scheduled at log offset {LogElapsed}",
                        remaining,
                        logElapsed);

                    await Task.Delay(remaining);
                }

                LogFrameHumanReadable(sf.Frame);
                await _mieTcpServer.SendFrameAsync(sf.Frame);
            }

            _logger.LogInformation(
                "RealTime scheduling finished (StartFrom=Specific). Sent {Count} frames between log times {Start} and {End} (slice from {SliceStart}).",
                slice.Count,
                slice.First().TimeOfDay,
                slice.Last().TimeOfDay,
                StartAtTimeOfDay);
        }
    }

    // ========= MODO SECUENCIAL (mensaje tras mensaje con delay fijo) =========

    private async Task ReplaySequentialAsync(List<ScheduledFrame> scheduledFrames)
    {
        var nowTime = DateTime.Now.TimeOfDay;

        // Igual que en RealTime, aplicamos el mismo cutoff
        var cutoff = StartFrom == "Specific"
            ? StartAtTimeOfDay
            : nowTime;

        var ordered = scheduledFrames
            .Where(f => f.TimeOfDay >= cutoff)
            .OrderBy(f => f.TimeOfDay)
            .ToList();

        if (ordered.Count == 0)
        {
            _logger.LogWarning(
                "Sequential replay: no frames found with TimeOfDay >= {Cutoff}. Current time={NowTime}",
                cutoff,
                nowTime);
            return;
        }

        _logger.LogInformation(
            "Sequential replay: sending {Count} frames with a fixed delay of {Delay} between frames, starting at cutoff {Cutoff}.",
            ordered.Count,
            _sequentialDelay,
            cutoff);

        for (var i = 0; i < ordered.Count; i++)
        {
            var sf = ordered[i];

            LogFrameHumanReadable(sf.Frame);
            await _mieTcpServer.SendFrameAsync(sf.Frame);

            // Delay sólo si no es el último frame
            if (i < ordered.Count - 1 && _sequentialDelay > TimeSpan.Zero) await Task.Delay(_sequentialDelay);
        }

        _logger.LogInformation(
            "Sequential replay finished. Sent {Count} frames starting from {Cutoff}.",
            ordered.Count,
            cutoff);
    }

    /// <summary>
    ///     Extrae todas las tramas binarias que haya en una línea del log.
    ///     Formato esperado: [fecha][CTC/estación] + bytes crudos de las tramas.
    /// </summary>
    private IEnumerable<byte[]> ExtractFramesFromLogLine(string line)
    {
        if (string.IsNullOrEmpty(line))
            yield break;

        _logger.LogDebug("==================================================");
        _logger.LogDebug("Log line: {Line}", line);

        var firstBracket = line.IndexOf(']');
        if (firstBracket < 0)
        {
            _logger.LogDebug("First ']' not found. Line ignored.");
            yield break;
        }

        var secondBracket = line.IndexOf(']', firstBracket + 1);
        if (secondBracket < 0)
        {
            _logger.LogDebug("Second ']' not found. Line ignored.");
            yield break;
        }

        var payloadStart = secondBracket + 1;
        if (payloadStart >= line.Length)
        {
            _logger.LogDebug("No payload after second ']'. Line ignored.");
            yield break;
        }

        var tail = line.Substring(payloadStart);
        tail = tail.TrimEnd('\r', '\n');

        if (tail.Length == 0)
        {
            _logger.LogDebug("Payload empty after TrimEnd. Line ignored.");
            yield break;
        }

        _logger.LogDebug("Tail TEXT (frames part): '{Tail}'", tail);

        var buffer = Encoding.Latin1.GetBytes(tail);
        _logger.LogDebug("Buffer length: {Length}", buffer.Length);
        _logger.LogDebug("Buffer HEX: {Hex}", BytesToHex(buffer));

        var offset = 0;
        var frameIndex = 0;

        while (offset < buffer.Length)
        {
            var remaining = buffer.Length - offset;
            var payloadLength = buffer[offset];

            _logger.LogDebug(
                "Offset: {Offset}, Remaining: {Remaining}, PayloadLength: {PayloadLength}",
                offset, remaining, payloadLength);

            if (payloadLength == 0)
            {
                _logger.LogDebug("PayloadLength = 0. Stop processing this line.");
                yield break;
            }

            var frameTotalLength = 2 + payloadLength;
            _logger.LogDebug("Calculated frameTotalLength: {FrameTotalLength}", frameTotalLength);

            if (remaining < frameTotalLength)
            {
                _logger.LogDebug(
                    "Remaining ({Remaining}) < frameTotalLength ({FrameTotalLength}). Line seems truncated, stop.",
                    remaining, frameTotalLength);
                yield break;
            }

            var frame = new byte[frameTotalLength];
            Buffer.BlockCopy(buffer, offset, frame, 0, frameTotalLength);

            frameIndex++;
            _logger.LogDebug("Frame #{FrameIndex} HEX: {Hex}", frameIndex, BytesToHex(frame));
            _logger.LogDebug("Frame #{FrameIndex} Base64: {Base64}", frameIndex, Convert.ToBase64String(frame));

            yield return frame;

            offset += frameTotalLength;
            _logger.LogDebug("New offset after frame #{FrameIndex}: {Offset}", frameIndex, offset);
        }

        _logger.LogDebug("End of buffer reached for this line.");
    }

    private bool TryGetFrameEventTime(byte[] frame, out DateTime eventTime)
    {
        eventTime = default;

        if (frame == null || frame.Length < 3)
            return false;

        var eventId = frame[1];
        var index = 2;

        switch (eventId)
        {
            case 1:
            case 2:
            case 3:
            case 4:
            case 5:
            case 6:
            case 7:
            case 18:
            case 19:
            case 20:
            case 21:
            case 22:
            case 24:
            case 25:
            case 26:
            case 27:
            case 28:
            case 29:
                ReadAscii(frame, ref index, 4); // Emisor
                ReadAscii(frame, ref index, 4); // Dest
                var rawFecha = ReadAscii(frame, ref index, 14);
                var dt = ParseFecha(rawFecha);
                if (dt.HasValue)
                {
                    eventTime = dt.Value;
                    return true;
                }

                return false;

            default:
                return false;
        }
    }

    private void LogFrameHumanReadable(byte[] frame)
    {
        if (frame == null || frame.Length < 3)
        {
            _logger.LogWarning("Invalid frame (too short). Raw: {Hex}", BytesToHex(frame ?? []));
            return;
        }

        var payloadLength = frame[0];
        var eventId = frame[1];
        var index = 2;

        var eventName = GetEventName(eventId);

        _logger.LogInformation(
            "MIE Frame: Len={Len}, Event={EventId} ({EventName}), TotalBytes={TotalBytes}",
            payloadLength, eventId, eventName, frame.Length);

        try
        {
            switch (eventId)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);
                    var tn = ReadAscii(frame, ref index, 5);
                    var stn = ReadAscii(frame, ref index, 3);
                    var obj = ReadAscii(frame, ref index, 6);
                    var dirChar = (char)frame[index++];

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia} TN={TN} STN={STN} OBJ={OBJ} DIR={Dir}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia, tn, stn, obj, dirChar);
                    break;
                }

                case 7:
                case 18:
                case 19:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia);
                    break;
                }

                case 20:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);
                    var tn = ReadAscii(frame, ref index, 5);
                    var stn = ReadAscii(frame, ref index, 3);
                    var obj = ReadAscii(frame, ref index, 6);

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia} TN={TN} STN={STN} OBJ={OBJ}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia, tn, stn, obj);
                    break;
                }

                case 21:
                case 22:
                case 24:
                case 25:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);
                    var stn = ReadAscii(frame, ref index, 3);
                    var obj = ReadAscii(frame, ref index, 6);

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia} STN={STN} OBJ={OBJ}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia, stn, obj);
                    break;
                }

                case 26:
                case 27:
                case 28:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);
                    var stn = ReadAscii(frame, ref index, 3);

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia} STN={STN}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia, stn);
                    break;
                }

                case 29:
                {
                    var emisor = ReadAscii(frame, ref index, 4);
                    var dest = ReadAscii(frame, ref index, 4);
                    var rawFecha = ReadAscii(frame, ref index, 14);
                    var fecha = ParseFecha(rawFecha);
                    var secuencia = ReadUInt16Le(frame, ref index);
                    var sys = ReadAscii(frame, ref index, 3);

                    _logger.LogInformation(
                        "Event {EventId} ({EventName}) | Emisor={Emisor} Dest={Dest} Fecha={Fecha} Secuencia={Secuencia} SYS={SYS}",
                        eventId, eventName,
                        emisor, dest,
                        fecha?.ToString("yyyy-MM-dd HH:mm:ss") ?? rawFecha,
                        secuencia, sys);
                    break;
                }

                default:
                    _logger.LogInformation(
                        "Unknown event {EventId} ({EventName}). Raw frame HEX: {Hex}",
                        eventId, eventName, BytesToHex(frame));
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error parsing MIE frame. Raw frame HEX: {Hex}", BytesToHex(frame));
        }
    }

    private static string GetEventName(byte eventId)
    {
        return eventId switch
        {
            1 => "Entrada de tren",
            2 => "Salida de tren",
            3 => "Alarma de tren",
            4 => "Ocupación CV con TN",
            5 => "Liberación CV con TN",
            6 => "Itinerario de tren con TN",
            7 => "Control de la comunicación",
            18 => "ACK",
            19 => "NACK",
            20 => "Alarma de rebase de señal",
            21 => "Fusión de lámpara roja",
            22 => "Pérdida comprobaciones aguja/calce",
            24 => "Ocupación intempestiva de CV",
            25 => "Pluma rota (PN)",
            26 => "Falta de energía 2.200V",
            27 => "Falta de energía local",
            28 => "Alarma (tipo 28)",
            29 => "Alarma sistema CTC (SYS)",
            _ => "Desconocido"
        };
    }

    private static string ReadAscii(byte[] buffer, ref int index, int length)
    {
        var s = Encoding.ASCII.GetString(buffer, index, length);
        index += length;
        return s.Trim();
    }

    private static ushort ReadUInt16Le(byte[] buffer, ref int index)
    {
        if (index + 2 > buffer.Length)
            throw new IndexOutOfRangeException("Not enough bytes to read UInt16.");

        var value = (ushort)(buffer[index] | (buffer[index + 1] << 8));
        index += 2;
        return value;
    }

    private static DateTime? ParseFecha(string rawFecha)
    {
        if (rawFecha.Length != 14)
            return null;

        if (DateTime.TryParseExact(
                rawFecha,
                "yyyyMMddHHmmss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dt))
            return dt;

        return null;
    }

    private static string BytesToHex(byte[] data)
    {
        if (data == null || data.Length == 0)
            return string.Empty;

        var sb = new StringBuilder(data.Length * 3);
        for (var i = 0; i < data.Length; i++)
        {
            sb.Append(data[i].ToString("X2"));
            if (i < data.Length - 1)
                sb.Append(' ');
        }

        return sb.ToString();
    }

    // ========= MODELO Y DEMÁS MÉTODOS AUXILIARES =========

    private readonly record struct ScheduledFrame(TimeSpan TimeOfDay, byte[] Frame);
}
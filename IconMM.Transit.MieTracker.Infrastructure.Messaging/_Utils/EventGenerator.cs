using System.Text;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging._Utils;

public static class EventGenerator
{
    // PROVISIONAL:
    // Frame = [ eventType(1) | lenSender(1) | sender(ASCII) | lenReceiver(1) | receiver(ASCII) ]
    public static byte[] StartCommunicationMessage(string sender, string receiver)
    {
        var now = DateTime.Now.ToString("yyyyMMddHHmmss");
        ushort sequence = 0; // 2 bytes, LSB first
        var frame = new byte[26]; // 2 bytes + 24 bytes base

        frame[0] = 24;
        frame[1] = (byte)EventType.FRAME_SIA_INIT_COMUNICATION;

        // Copy fields
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(sender), 0, frame, 2, 4);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(receiver), 0, frame, 6, 4);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(now), 0, frame, 10, 14);

        // Sequence (LSB First)
        frame[24] = (byte)(sequence & 0xFF); // LSB
        frame[25] = (byte)((sequence >> 8) & 0xFF); // MSB

        return frame;
    }

    public static byte[] SiaSubscriptionEventMessage(string sender, string receiver, int[] events)
    {
        // En SIA nos suscribimos a estos tipos de eventos
        var body = events.Select(v => checked((byte)v)).ToArray();

        return BuildFrame((byte)EventType.FRAME_SIA_EVENT_SUBSCRIPTION, sender, receiver, 0, body);
    }

    public static byte[] MieSubscriptionEventMessage(string sender, string receiver, int[] events)
    {
        // Normaliza a 4 ASCII exactos (rellena o recorta)
        var sse = (sender ?? string.Empty).PadRight(4).Substring(0, 4);
        var mie = (receiver ?? string.Empty).PadRight(4).Substring(0, 4);

        // Filtra eventos válidos 0..255 y limita al máximo que cabe en un byte de LEN
        const int fixedPayload = 25; // 4+4+14+2+1
        const int maxLen = 255; // LEN es 1 byte
        var maxEvents = maxLen - fixedPayload; // 230 como máximo

        var evBytes = (events ?? [])
            .Where(e => e is >= 0 and <= 255) // <-- dentro de rango
            .Take(maxEvents) // evita overflow de LEN
            .Select(e => (byte)e)
            .ToArray();

        var n = evBytes.Length;
        var payloadLen = fixedPayload + n;
        var frame = new byte[payloadLen + 2]; // total = LEN + 2

        // Cabecera
        frame[0] = (byte)payloadLen; // LEN excluye [LEN][TYPE]
        frame[1] = (byte)EventType.FRAME_SIA_EVENT_SUBSCRIPTION; // 8

        // Campos fijos
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(sse), 0, frame, 2, 4);
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(mie), 0, frame, 6, 4);

        var now = DateTime.Now.ToString("yyyyMMddHHmmss"); // 14 chars
        Buffer.BlockCopy(Encoding.ASCII.GetBytes(now), 0, frame, 10, 14);

        ushort sequence = 0; // LSB primero
        frame[24] = (byte)(sequence & 0xFF);
        frame[25] = (byte)((sequence >> 8) & 0xFF);

        frame[26] = (byte)'1'; // MOD: '1' => inmediato

        // Eventos (bloque completo, más eficiente y sin índices fuera de rango)
        Buffer.BlockCopy(evBytes, 0, frame, 27, n);

        // Comprobación final
        return frame.Length != frame[0] + 2 ? [] : frame;
    }


    public static byte[] SiaSubscriptionObjectMessage(string sender, string receiver, string station)
    {
        var stationName = Encoding.ASCII.GetBytes(station);

        //byte[] payload = [32, 32, 32, 0, 49, 55, 48, 48, 48, 32];
        List<byte[]> rawFrame =
        [
            [32, 32, 32, 0],
            stationName,
            [32]
        ];
        var payload = rawFrame.SelectMany(x => x).ToArray();
        return BuildFrame((byte)EventType.FRAME_MIE_OBJECT_SUBSCRIPTION, sender, receiver, 0, payload);
    }

    /// <summary>
    ///     Set the frame size
    /// </summary>
    private static void SetFrameSize(byte[] frame, byte size)
    {
        frame[0] = size;
    }

    /// <summary>
    ///     Set the frame type
    /// </summary>
    private static void SetFrameType(byte[] frame, byte eventType)
    {
        frame[1] = eventType;
    }

    /// <summary>
    ///     Set the frame body. The body is the data that goes next to the sequence
    ///     The message structure is: length, event, sender, receiver, date, sequence, body
    /// </summary>
    private static void SetFrameBody(byte[] frame, byte[] body)
    {
        Buffer.BlockCopy(body, 0, frame, 26, body.Length);
    }

    /// <summary>
    ///     Set the frame sender
    /// </summary>
    private static void SetFrameSender(byte[] frame, byte[] sender)
    {
        //Sender is always 4 bytes long
        Buffer.BlockCopy(sender, 0, frame, 2, 4);
    }

    /// <summary>
    ///     Set the frame receiver
    /// </summary>
    private static void SetFrameReceiver(byte[] frame, byte[] receiver)
    {
        //Receiver is always 4 bytes long
        Buffer.BlockCopy(receiver, 0, frame, 6, 4);
    }

    /// <summary>
    ///     Set the frame time
    /// </summary>
    private static void SetFrameTime(byte[] frame, DateTime time)
    {
        var formattedDateTime = time.ToString("yyyyMMddHHmmss");
        var bytesDate = Encoding.ASCII.GetBytes(formattedDateTime);
        Buffer.BlockCopy(bytesDate, 0, frame, 10, 14);
    }

    /// <summary>
    ///     Set the frame sequence
    /// </summary>
    private static void SetFrameSequence(byte[] frame, ushort sequence)
    {
        Buffer.BlockCopy(BitConverter.GetBytes(sequence), 0, frame, 24, 2);
    }

    private static byte[] BuildFrame(byte eventType, string sender, string receiver, ushort sequence, byte[] body)
    {
        // tamaño total del frame (cabecera + body)
        var frameSize = 26 + body.Length;
        var frame = new byte[frameSize];
        SetFrameSize(frame, (byte)(frameSize - 2));
        SetFrameType(frame, eventType);
        SetFrameSender(frame, Encoding.ASCII.GetBytes(sender));
        SetFrameReceiver(frame, Encoding.ASCII.GetBytes(receiver));
        SetFrameTime(frame, DateTime.Now);
        SetFrameSequence(frame, sequence);
        SetFrameBody(frame, body);

        return frame;
    }


    public static byte[] DataRequestMessage(string sender, string receiver, int mode)
    {
        if (mode != 0 && mode != 1) return [];

        return BuildFrame((byte)EventType.FRAME_DATA_REQUEST, sender, receiver, 0,
            Encoding.ASCII.GetBytes($"{mode}"));
    }

    public static byte[] MieSubscriptionAll(string sender, string receiver)
    {
        return MieSubscriptionMessage(sender, receiver, [
            new MieObjectDto
            {
                Stn = "***",
                Obj = "******",
                Type = 255
            }
        ]).First();
    }

    public static List<byte[]> MieSubscriptionMessage(
        string sender,
        string receiver,
        List<MieObjectDto>? objects)
    {
        const int fixedPayload = 24; // SSE(4)+MIE(4)+Fecha(14)+Seq(2)
        const int tripletSize = 10; // STN(3)+OBJ(6)+TYPE(1)
        const int maxLenByte = 255;
        const int maxPerFrame = (maxLenByte - fixedPayload) / tripletSize; // 23

        // Normalize + drop placeholders
        var normalized = NormalizeTriplets(objects);

        // If nothing valid remains -> subscribe to ALL (spec)
        if (normalized.Count == 0) normalized.Add(new MieObjectDto { Stn = "***", Obj = "******", Type = 255 });

        // Chunk into frames of up to 23 triplets
        var frames = new List<byte[]>();
        for (var i = 0; i < normalized.Count; i += maxPerFrame)
        {
            var slice = normalized.Skip(i).Take(maxPerFrame).ToList();
            frames.Add(BuildMsg30Internal(sender, receiver, slice));
        }

        return frames;

        // ---- helpers ----

        static List<MieObjectDto> NormalizeTriplets(List<MieObjectDto>? objs)
        {
            var list = new List<MieObjectDto>();
            if (objs == null) return list;

            foreach (var o in objs)
            {
                // Treat “placeholders” as empty and drop them:
                var isPlaceholder = string.IsNullOrWhiteSpace(o.Stn)
                                    && string.IsNullOrWhiteSpace(o.Obj)
                                    && o.Type == 0;
                if (isPlaceholder) continue;

                var stn = (o.Stn ?? string.Empty).Trim();
                var obj = (o.Obj ?? string.Empty).Trim();
                var type = o.Type < 0 || o.Type > 255 ? 255 : o.Type;

                list.Add(new MieObjectDto { Stn = stn, Obj = obj, Type = type });
            }

            return list;
        }

        static byte[] FitAscii(string? text, int length)
        {
            var s = text ?? string.Empty;
            if (s.Length > length) s = s[..length];
            else if (s.Length < length) s = s.PadRight(length, ' ');
            return Encoding.ASCII.GetBytes(s);
        }

        static byte[] BuildMsg30Internal(string sender, string receiver, List<MieObjectDto> triplets)
        {
            const byte msg30Type = 30;

            var sse = FitAscii(sender, 4);
            var mie = FitAscii(receiver, 4);

            var n = triplets.Count;
            var payloadLen = 24 + n * 10; // LEN excludes [LEN][TYPE]
            var frame = new byte[payloadLen + 2];

            // Header
            frame[0] = (byte)payloadLen;
            frame[1] = msg30Type;

            // SSE/MIE
            Buffer.BlockCopy(sse, 0, frame, 2, 4);
            Buffer.BlockCopy(mie, 0, frame, 6, 4);

            // Fecha yyyyMMddHHmmss (UTC recommended)
            var whenStr = DateTime.Now.ToString("yyyyMMddHHmmss");
            Buffer.BlockCopy(Encoding.ASCII.GetBytes(whenStr), 0, frame, 10, 14);

            // Sequence (LSB first). Replace with your real counter if you have one.
            ushort sequence = 0;
            frame[24] = (byte)(sequence & 0xFF);
            frame[25] = (byte)((sequence >> 8) & 0xFF);

            // Triplets
            var offset = 26;
            foreach (var t in triplets)
            {
                var stn = FitAscii(t.Stn, 3);
                var obj = FitAscii(t.Obj, 6);
                Buffer.BlockCopy(stn, 0, frame, offset, 3);
                offset += 3;
                Buffer.BlockCopy(obj, 0, frame, offset, 6);
                offset += 6;
                frame[offset++] = (byte)t.Type; // 0..255
            }

            // Final guard
            if (frame.Length != frame[0] + 2)
                throw new InvalidOperationException("Message 30 length mismatch.");

            return frame;
        }
    }

    /// <summary>
    ///     Crea un frame MIE de ACK (evento 18):
    ///     LEN=24, TYPE=18, SSE(4), MIE(4), Fecha(14), Seq(2), sin body.
    /// </summary>
    public static byte[] MieAckMessage(string sender, string receiver, ushort sequence)
    {
        // Body vacío: el BuildFrame generará un frame de 26 bytes (LEN=24 + 2 cabecera)
        return BuildFrame((int)EventType.FRAME_SIA_ACK, sender, receiver, sequence, Array.Empty<byte>());
    }
}
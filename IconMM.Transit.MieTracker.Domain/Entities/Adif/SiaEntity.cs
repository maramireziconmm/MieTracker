using System.Globalization;
using System.Text;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities.Adif;

public class SiaEntity
{
    public SiaEntity(byte[] rawData)
    {
        var body = GetFrameBody(rawData);
        Event = (EventType)GetFrameType(rawData);
        if (Event == EventType.FRAME_SIA_ACK) return;
        Sender = Encoding.ASCII.GetString(GetFrameSender(rawData));
        Receiver = Encoding.ASCII.GetString(GetFrameReceiver(rawData));
        Timestamp = GetFrameDate(rawData);
        Sequence = GetFrameSequence(rawData);
        Tn = Encoding.ASCII.GetString(body[..5]);
        Dir = -1;

        GetFrameData(this, body);
    }

    public DateTime Timestamp { get; set; }
    public EventType Event { get; set; }
    public EventType EventNemonic { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Receiver { get; set; } = string.Empty;
    public int Sequence { get; set; }

    /// <summary>
    ///     Train
    /// </summary>
    public string Tn { get; set; } = string.Empty;

    /// <summary>
    ///     Station
    /// </summary>
    public string? Stn { get; set; }

    /// <summary>
    ///     Direction
    /// </summary>
    public int Dir { get; set; }

    /// <summary>
    ///     Train new
    /// </summary>
    public string? TnNew { get; set; }

    public int? Via { get; set; }

    // Estimated time of arrival
    public int? Eta { get; set; }
    public string? Destination { get; set; }

    /// <summary>
    ///     Get the frame type
    /// </summary>
    private static int GetFrameType(byte[] rawData)
    {
        return rawData[1];
    }

    /// <summary>
    ///     Get the frame body
    /// </summary>
    private static byte[] GetFrameBody(byte[] rawData)
    {
        return rawData[26..];
    }

    /// <summary>
    ///     Get the frame sender
    /// </summary>
    private static byte[] GetFrameSender(byte[] rawData)
    {
        return rawData[2..6];
    }

    /// <summary>
    ///     Get the frame receiver
    /// </summary>
    private static byte[] GetFrameReceiver(byte[] rawData)
    {
        return rawData[6..10];
    }

    /// <summary>
    ///     Get the frame date
    /// </summary>
    private static DateTime GetFrameDate(byte[] rawData)
    {
        var dateString = Encoding.ASCII.GetString(rawData[10..24]);
        return !DateTime.TryParseExact(dateString, "yyyyMMddHHmmss", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date)
            ? DateTime.Now
            : date;
    }

    private static string GetCstn(byte[] rawData)
    {
        return Encoding.ASCII.GetString(rawData[5..10]);
    }

    private static byte GetDir(byte[] rawData)
    {
        return rawData[10];
    }

    private static byte GetVia(byte[] rawData)
    {
        return rawData[11];
    }

    private static int GetEta(byte[] rawData)
    {
        return int.TryParse(Encoding.ASCII.GetString(rawData[12..16]), out var eta) ? eta : 0;
    }

    /// <summary>
    ///     Get the frame sequence
    /// </summary>
    private static ushort GetFrameSequence(byte[] rawData)
    {
        return (ushort)((rawData[25] << 8) | rawData[24]);
    }

    private static SiaEntity GetFrameData(SiaEntity entity, byte[] body)
    {
        entity.Stn = GetCstn(body);
        entity.Dir = GetDir(body);

        switch (entity.Event)
        {
            case EventType.FRAME_SIA_PREANUNCIO:
                entity.Eta = GetEta(body);
                entity.Via = GetVia(body);
                entity.Destination = Encoding.ASCII.GetString(body[16..28]);
                break;

            case EventType.FRAME_SIA_APROXIMACION:
            case EventType.FRAME_SIA_ESTACIONAMIENTO:
            case EventType.FRAME_SIA_SALIDA:
                entity.Via = GetVia(body);
                entity.Destination = Encoding.ASCII.GetString(body[12..24]);
                break;

            case EventType.FRAME_SIA_CAMBIO_NUMERO:
                entity.TnNew = GetCstn(body);
                entity.Destination = Encoding.ASCII.GetString(body[11..23]);
                break;

            case EventType.FRAME_SIA_ANULACION:
                entity.Dir = 0;
                break;
        }

        return entity;
    }
}
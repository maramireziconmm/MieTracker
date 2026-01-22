using System.Globalization;
using System.Text;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities.Adif;

public class MieMessageEntity
{
    public MieMessageEntity()
    {
    }

    public MieMessageEntity(ReadOnlySpan<byte> frame)
    {
        Event = (EventType)frame[1];
        Emitter = Encoding.ASCII.GetString(frame.Slice(2, 4)).TrimEnd(' ');
        Receiver = Encoding.ASCII.GetString(frame.Slice(6, 4)).TrimEnd(' ');
        var dateStr = Encoding.ASCII.GetString(frame.Slice(10, 14));
        if (!DateTime.TryParseExact(dateStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None,
                out var ts))
            Timestamp = DateTime.MinValue;

        Timestamp = ts;

        // Secuencia LSB → [24]=LSB, [25]=MSB
        Sequence = (ushort)(frame[24] | (frame[25] << 8));

        TrainNumber = Encoding.ASCII.GetString(frame.Slice(26, 5)).TrimEnd(' ');
        StationName = Encoding.ASCII.GetString(frame.Slice(31, 3)).TrimEnd(' ');
        Object = Encoding.ASCII.GetString(frame.Slice(34, 6)).TrimEnd(' '); // [34..40)

        var rawDir = frame[40];
        byte dirBit = rawDir switch { (byte)'0' => 0, (byte)'1' => 1, _ => rawDir };
        Direction = dirBit == 1 ? Direction.Right : Direction.Left;
    }

    public EventType Event { get; set; }
    public string EventNemonic { get; set; } = string.Empty;
    public string Emitter { get; set; }
    public string Receiver { get; set; }
    public DateTime Timestamp { get; set; }
    public ushort Sequence { get; set; }
    public string TrainNumber { get; set; }
    public string StationName { get; set; }
    public string StationNemonic { get; set; }
    public string Object { get; set; }
    public Direction Direction { get; set; }
    public int DelayIn { get; set; }
    public int DelayOut { get; set; }
    public bool IsForTopMaster { get; set; }

    public MieMessageEntity DeepClone()
    {
        return new MieMessageEntity
        {
            Event = Event,
            EventNemonic = EventNemonic,
            Emitter = Emitter,
            Receiver = Receiver,
            Timestamp = Timestamp,
            Sequence = Sequence,
            TrainNumber = TrainNumber,
            StationName = StationName,
            StationNemonic = StationNemonic,
            Object = Object,
            Direction = Direction,
            DelayIn = DelayIn,
            DelayOut = DelayOut,
            IsForTopMaster = IsForTopMaster
        };
    }
}
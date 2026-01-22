using System.Runtime.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Enums;

public enum TrainRouteType
{
    [EnumMember(Value = "Unknown")] Unknown = 0,
    [EnumMember(Value = "Origin")] Origin = 1,
    [EnumMember(Value = "Destination")] Destination = 2,
    [EnumMember(Value = "Commercial")] Commercial = 3,
    [EnumMember(Value = "NonCommercial")] NonCommercial = 4,
    [EnumMember(Value = "Technical")] Technical = 5
}
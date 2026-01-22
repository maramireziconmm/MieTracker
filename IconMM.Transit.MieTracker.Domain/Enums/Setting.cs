using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Setting
{
    [EnumMember(Value = "ConnectorProtocol")]
    ConnectorProtocol,

    [EnumMember(Value = "ConnectorConfiguration")]
    ConnectorConfiguration,

    [EnumMember(Value = "ThirdPartyProtocol")]
    ThirdPartyProtocol,

    [EnumMember(Value = "ThirdPartyConfiguration")]
    ThirdPartyConfiguration,

    [EnumMember(Value = "ClientName")] ClientName,

    [EnumMember(Value = "ClientProtocol")] ClientProtocol,

    [EnumMember(Value = "ClientConfiguration")]
    ClientConfiguration,

    [EnumMember(Value = "Unknown")] Unknown
}
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

public class TrainEntity
{
    [JsonProperty("NombreTren")] public string? Name { get; set; } = string.Empty;

    [JsonProperty("ComposicionTren")] public string? Composition { get; set; } = string.Empty;

    [JsonProperty("DestinoTren")] public int? Destination { get; set; }
}
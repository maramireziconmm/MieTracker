using IconMM.Transit.MieTracker.Domain.Enums;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

public class CtcV20MessageEntity
{
    [JsonProperty("TipoMensaje")] public EventType Event { get; set; }

    [JsonProperty("Indice")] public string Index { get; set; } = string.Empty;

    [JsonProperty("Linea")] public int Line { get; set; }

    [JsonProperty("TrenPrevio")] public TrainEntity? PreviousTrain { get; set; }

    [JsonProperty("TrenNuevo")] public TrainEntity? CurrentTrain { get; set; }

    [JsonProperty("TipoElemento")] public ElementType ElementType { get; set; }

    [JsonProperty("NroTren")] public int TrainNumber { get; set; }

    [JsonProperty("Trenes")] public TrainEntity[] trains { get; set; } = [];

    [JsonProperty("NombreCV")] public string CvName { get; set; } = string.Empty;

    [JsonProperty("Estado")] public State State { get; set; }

    [JsonProperty("cpu")] public int Cpu { get; set; }

    [JsonProperty("telemando")] public int Telemando { get; set; }

    [JsonProperty("n_elementos")] public int N_elementos { get; set; }

    [JsonProperty("NumTrenesCv")] public int NumTrenesCv { get; set; }
}
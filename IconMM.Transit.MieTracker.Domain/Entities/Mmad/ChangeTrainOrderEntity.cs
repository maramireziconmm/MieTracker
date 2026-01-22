using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class ChangeTrainOrderEntity
{
    [XmlElement("Hora")] public string Hour { get; set; } = string.Empty;

    [XmlElement("Lin")] public int Line { get; set; }

    [XmlElement("CV")] public string Cv { get; set; } = string.Empty;

    [XmlElement("NumeroTrenAnt")] public string LastTrainNumber { get; set; } = string.Empty;

    [XmlElement("NumeroTrenNuevo")] public string ActualTrainNumber { get; set; } = string.Empty;
}
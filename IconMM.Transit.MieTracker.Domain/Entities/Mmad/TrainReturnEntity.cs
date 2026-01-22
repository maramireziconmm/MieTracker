using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class TrainReturnEntity
{
    [XmlElement("Hora")] public string Hour { get; set; } = string.Empty;

    [XmlElement("Lin")] public int Line { get; set; }

    [XmlElement("CV")] public string Cv { get; set; } = string.Empty;

    [XmlElement("NumeroTrenVuelve")] public string Train { get; set; } = string.Empty;
}
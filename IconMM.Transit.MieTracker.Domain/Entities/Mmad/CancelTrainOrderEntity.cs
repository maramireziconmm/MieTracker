using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class CancelTrainOrderEntity
{
    [XmlElement("Hora")] public string Hour { get; set; } = string.Empty;

    [XmlElement("Lin")] public int Line { get; set; }

    [XmlElement("CV")] public string Cv { get; set; } = string.Empty;

    [XmlElement("NumeroTrenAnulado")] public string CancelledTrain { get; set; } = string.Empty;

    [XmlElement("NumeroTrenNuevo")] public string NewCancelledTrain { get; set; } = string.Empty;
}
using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class OrderTrainGarageLockInEntity
{
    [XmlElement("Hora")] public string Hora { get; set; } = string.Empty;

    [XmlElement("Lin")] public int Linea { get; set; }

    [XmlElement("CV")] public string Cv { get; set; } = string.Empty;

    [XmlElement("Tren")] public string Tren { get; set; } = string.Empty;

    [XmlElement("CentroEncierre")] public string CentroEncierre { get; set; } = string.Empty;

    [XmlElement("andenEncierre")] public string AndenEncierre { get; set; } = string.Empty;
}
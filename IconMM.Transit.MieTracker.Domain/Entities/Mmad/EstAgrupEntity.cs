using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class EstAgrupEntity
{
    [XmlElement("Hora")] public required string Hora { get; set; }

    [XmlElement("EstElem")] public List<ElementStatusEntity> EstElemList { get; set; } = [];
}
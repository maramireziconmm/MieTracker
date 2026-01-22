using System.Xml.Serialization;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class CtcMessageEntity
{
    [XmlElement("EstAgrup")] public EstAgrupEntity? EstAgrup { get; set; }

    [XmlElement("OLCv")] public OlCvEntity? OlCv { get; set; }

    [XmlElement("Encierres")] public TrainGarageLockInEntity? Encierres { get; set; }

    [XmlElement("DescripcionTrenes")] public TrainDescriptionEntity? TrainDescription { get; set; }

    public EventType EventType { get; set; }
}
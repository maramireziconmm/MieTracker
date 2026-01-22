using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class TrainGarageLockInEntity
{
    [XmlElement("OrdenPrevisionEncierre")]
    public OrderTrainGarageLockInEntity OrdenPrevisionEncierre { get; set; } = new();
}
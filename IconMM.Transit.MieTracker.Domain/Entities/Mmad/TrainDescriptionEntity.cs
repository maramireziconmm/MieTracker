using System.Xml.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class TrainDescriptionEntity
{
    [XmlElement("OrdenCambioTren")] public ChangeTrainOrderEntity? ChangeTrainOrder { get; set; }

    [XmlElement("OrdenAnularTren")] public CancelTrainOrderEntity? CancelTrainOrder { get; set; }

    [XmlElement("VueltaTren")] public TrainReturnEntity? TrainReturn { get; set; }
}
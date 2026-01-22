using System.Xml.Serialization;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities.Mmad;

public class OlCvEntity
{
    [XmlElement("Hora")] public string Hora { get; set; } = string.Empty;

    [XmlElement("Lin")] public int Linea { get; set; }

    [XmlElement("Flag")] public bool Flag { get; set; }

    [XmlElement("Tren")] public string Tren { get; set; } = string.Empty;

    [XmlElement("CV")] public string CV { get; set; } = string.Empty;

    [XmlElement("Compo")] public string Compo { get; set; } = string.Empty;

    [XmlIgnore] public Direction Sentido { get; set; }

    [XmlElement("Sen")]
    public int SentidoRaw
    {
        get => (int)Sentido;
        set => Sentido = (Direction)value;
    }


    [XmlElement("Des")] public int Destino { get; set; }
}
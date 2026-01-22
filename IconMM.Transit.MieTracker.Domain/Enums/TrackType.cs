using System.Runtime.Serialization;

namespace IconMM.Transit.MieTracker.Domain.Enums;

public enum TrackType
{
    [EnumMember(Value = "CV_Trayecto")] CvTrayecto = 0,

    [EnumMember(Value = "CV_Posterior")] CvPosterior = 1,

    [EnumMember(Value = "CV_Cochera")] CvCochera = 2,

    [EnumMember(Value = "VA_Anterior_Superior")]
    VaAnteriorSuperior = 3,

    [EnumMember(Value = "VA_Posterior_Superior")]
    VaPosteriorSuperior = 4,

    [EnumMember(Value = "VA_Anterior_Inferior")]
    VaAnteriorInferior = 5,

    [EnumMember(Value = "VA_Posterior_Inferior")]
    VaPosteriorInferior = 6,

    [EnumMember(Value = "CV_Punto_Control")]
    CvPuntoControl = 7,

    [EnumMember(Value = "Unknown")] Unknown = 99
}
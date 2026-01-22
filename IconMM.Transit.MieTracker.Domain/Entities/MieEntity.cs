using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

/// <summary>
///     Entidad que representa una MIE.
/// </summary>
public sealed class MieEntity
{
    /// <summary>
    ///     Id de la MIE
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Id externo de la MIE (en este caso viene de TransIT).
    /// </summary>
    public int ExternalControlSystem { get; set; }

    /// <summary>
    ///     Denominación de la MIE
    /// </summary>
    public string Denomination { get; set; } = string.Empty;

    /// <summary>
    ///     Configuración de la MIE
    /// </summary>
    public Dictionary<Setting, string> Settings { get; set; } = [];

    /// <summary>
    ///     Estado de la MIE (activo-true/inactivo-false)
    /// </summary>
    public bool IsActive { get; set; }
}
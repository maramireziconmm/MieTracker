using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class JobConfigurationEntity
{
    /// <summary>
    ///     Id. Esto es generado por MongoDB
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Expresión cron para programar jobs
    /// </summary>
    public string CronExpression { get; set; } = string.Empty;

    public EntityType EntityType { get; set; }
}
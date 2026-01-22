namespace IconMM.Transit.MieTracker.Domain.Entities;

public class TableSyncStatusEntity
{
    public string Id { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public DateTime LastUpdate { get; set; }
}
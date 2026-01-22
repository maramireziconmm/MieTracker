using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IControlPointRepository
{
    // Task<List<ControlPointEntity>> CreateMultiple(List<ControlPointEntity> entities);
    Task<List<ControlPointEntity>> UpsertMultiple(List<ControlPointEntity> entities);
    Task<bool> DeleteMultiple(List<ControlPointEntity> entities);
}
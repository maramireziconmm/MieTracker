using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IUpsertMultipleControlPointUseCase
{
    Task<List<ControlPointEntity>> ExecuteAsync(List<ControlPointEntity> entities);
}
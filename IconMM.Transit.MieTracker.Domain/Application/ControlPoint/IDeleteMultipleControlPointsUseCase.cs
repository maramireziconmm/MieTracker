using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IDeleteMultipleControlPointsUseCase
{
    Task<bool> ExecuteAsync(List<ControlPointEntity> entities);
}
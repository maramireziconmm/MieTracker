using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IGetAllControlPointsFromTransitUseCase
{
    Task<List<ControlPointEntity>> ExecuteAsync();
}
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IGetAllControlPointsFromMieTrackingUseCase
{
    Task<List<ControlPointEntity>> ExecuteAsync();
}
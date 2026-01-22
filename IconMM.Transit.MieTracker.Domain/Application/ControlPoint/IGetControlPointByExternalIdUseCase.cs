using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IGetControlPointByExternalIdUseCase
{
    Task<ControlPointEntity?> ExecuteAsync(int externalId);
}
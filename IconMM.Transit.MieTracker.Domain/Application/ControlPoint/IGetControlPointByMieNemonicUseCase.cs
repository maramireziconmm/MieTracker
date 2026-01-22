using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IGetControlPointByMieNemonicUseCase
{
    Task<ControlPointEntity?> ExecuteAsync(string nemonic);
}
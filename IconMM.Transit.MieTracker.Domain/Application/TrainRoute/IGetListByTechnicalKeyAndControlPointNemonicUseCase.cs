using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetListByTechnicalKeyAndControlPointNemonicUseCase
{
    Task<List<TrainRouteEntity>> ExecuteAsync(string technicalKey, string controlPointNemonic, Direction direction);
}
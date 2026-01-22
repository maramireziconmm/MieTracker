using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class DeleteMultipleControlPointsUseCase : IDeleteMultipleControlPointsUseCase
{
    private readonly IControlPointRepository _controlPointRepository;

    public DeleteMultipleControlPointsUseCase(IControlPointRepository controlPointRepository)
    {
        _controlPointRepository = controlPointRepository;
    }

    public async Task<bool> ExecuteAsync(List<ControlPointEntity> entities)
    {
        return await _controlPointRepository.DeleteMultiple(entities);
    }
}
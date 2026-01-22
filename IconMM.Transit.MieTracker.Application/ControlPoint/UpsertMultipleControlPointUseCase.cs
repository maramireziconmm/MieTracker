using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class UpsertMultipleControlPointUseCase : IUpsertMultipleControlPointUseCase
{
    private readonly IControlPointRepository _controlPointRepository;

    public UpsertMultipleControlPointUseCase(IControlPointRepository controlPointRepository)
    {
        _controlPointRepository = controlPointRepository;
    }

    public async Task<List<ControlPointEntity>> ExecuteAsync(List<ControlPointEntity> entities)
    {
        return await _controlPointRepository.UpsertMultiple(entities);
    }
}
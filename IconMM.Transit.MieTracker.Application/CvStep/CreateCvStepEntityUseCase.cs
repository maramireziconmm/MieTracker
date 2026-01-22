using IconMM.Transit.MieTracker.Domain.Application.CvStep;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.CvStep;

public class CreateCvStepEntityUseCase : ICreateCvStepEntityUseCase
{
    private readonly ICvStepRepository _cvStepRepository;

    public CreateCvStepEntityUseCase(ICvStepRepository cvStepRepository)
    {
        _cvStepRepository = cvStepRepository;
    }

    public async Task<CvStepEntity> ExecuteAsync(CvStepEntity entity)
    {
        return await _cvStepRepository.CreateAsync(entity);
    }
}
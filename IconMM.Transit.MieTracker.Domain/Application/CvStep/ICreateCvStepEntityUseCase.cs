using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.CvStep;

public interface ICreateCvStepEntityUseCase
{
    Task<CvStepEntity> ExecuteAsync(CvStepEntity entity);
}
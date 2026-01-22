using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ICvStepRepository
{
    Task<CvStepEntity> CreateAsync(CvStepEntity entity);
}
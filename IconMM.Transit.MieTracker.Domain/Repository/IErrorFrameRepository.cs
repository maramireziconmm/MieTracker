using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IErrorFrameRepository
{
    Task<ErrorFrameEntity> AddAsync(ErrorFrameEntity errorFrame);
}
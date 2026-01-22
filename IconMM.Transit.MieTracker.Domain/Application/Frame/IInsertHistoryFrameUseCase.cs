using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IInsertHistoryFrameUseCase
{
    Task ExecuteAsync(FrameEntity frameEntity);
}
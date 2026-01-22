using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IInsertMultipleHistoryFramesUseCase
{
    Task ExecuteAsync(List<FrameEntity> entities);
}
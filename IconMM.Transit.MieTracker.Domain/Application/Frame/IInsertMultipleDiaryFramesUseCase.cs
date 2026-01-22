using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IInsertMultipleDiaryFramesUseCase
{
    Task ExecuteAsync(List<FrameEntity> entities);
}
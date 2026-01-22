using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.ChangeStream;

public interface IChangeStreamEvent
{
    event EventHandler<FrameEntity> OnChangeReceived;
}
using IconMM.Transit.MieTracker.Domain.Messaging;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IHandleReceivedFrameUseCase
{
    Task ExecuteAsync(IMessagingClient messagingClient);
}
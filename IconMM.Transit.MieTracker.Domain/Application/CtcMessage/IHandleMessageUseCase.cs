using IconMM.Transit.MieTracker.Domain.Entities.Mmad;

namespace IconMM.Transit.MieTracker.Domain.Application.CtcMessage;

public interface IHandleMessageUseCase
{
    Task ExecuteAsync(CtcMessageEntity message);
}
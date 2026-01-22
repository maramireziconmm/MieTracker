using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;

public interface IHandleOtherElementsChangeMessageUseCase
{
    Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity);
}
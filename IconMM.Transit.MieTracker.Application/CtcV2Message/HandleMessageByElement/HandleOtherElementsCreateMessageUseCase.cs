using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByElement;

public class HandleOtherElementsCreateMessageUseCase : IHandleOtherElementsCreateMessageUseCase
{
    public Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        throw new NotImplementedException();
    }
}
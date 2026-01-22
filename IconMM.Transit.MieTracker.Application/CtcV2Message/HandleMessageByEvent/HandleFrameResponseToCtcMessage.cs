using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByEvent;

public class HandleFrameResponseToCtcMessage : IHandleFrameResponseToCtcMessage
{
    public Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        throw new NotImplementedException();
    }
}
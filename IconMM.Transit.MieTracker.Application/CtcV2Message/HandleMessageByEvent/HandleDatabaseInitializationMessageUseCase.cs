using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByEvent;

public class HandleDatabaseInitializationMessageUseCase : IHandleDatabaseInitializationMessageUseCase
{
    public Task<CtcV20MessageEntity> ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        throw new NotImplementedException();
    }
}
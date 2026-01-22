using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByEvent;

public interface IHandleDatabaseInitializationMessageUseCase
{
    Task<CtcV20MessageEntity> ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity);
}
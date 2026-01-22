using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;

namespace IconMM.Transit.MieTracker.Domain.Application.CtcMessage;

public interface IHandleTrainRenameMessageUseCase
{
    Task ExecuteAsync(CtcMessageEntity message, MieEntity mieEntity);
}
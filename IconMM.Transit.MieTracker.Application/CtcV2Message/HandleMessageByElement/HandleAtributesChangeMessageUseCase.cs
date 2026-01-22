using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByElement;

public class HandleAtributesChangeMessageUseCase : IHandleAtributesChangeMessageUseCase
{
    public Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        //TODO Ver como consigo el tren

        if (message.PreviousTrain is not null && message.CurrentTrain is not null)
        {
            //update del tren
        }
        else if (message.PreviousTrain is not null && message.CurrentTrain is null)
        {
            //Delete del tren
        }

        //creacion del nuevo tren
        return Task.CompletedTask;
    }
}
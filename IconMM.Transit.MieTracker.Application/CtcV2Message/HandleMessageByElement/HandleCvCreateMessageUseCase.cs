using IconMM.Transit.MieTracker.Domain.Application.CtcV2Message.HandleMessageByElement;
using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.CtcV2;

namespace IconMM.Transit.MieTracker.Application.CtcV2Message.HandleMessageByElement;

public class HandleCvCreateMessageUseCase : IHandleCvCreateMessageUseCase
{
    private readonly ICreateTrackUseCase _createTrackUseCase;

    public HandleCvCreateMessageUseCase(ICreateTrackUseCase createTrackUseCase)
    {
        _createTrackUseCase = createTrackUseCase;
    }

    public async Task ExecuteAsync(CtcV20MessageEntity message, MieEntity mieEntity)
    {
        var trackEntity = new TrackEntity
        {
            // ExternalDenomination = message.Index,
            Denomination = message.CvName
        };
        await _createTrackUseCase.ExecuteAsync(trackEntity);
    }
}
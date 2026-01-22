using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;

public interface IClientEventLogicHandler
{
    Task ExecuteAsync(FrameEntity entity);
}
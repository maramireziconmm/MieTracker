using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Messaging;

public interface IMessagingClient
{
    // event EventHandler<FrameEntity> OnFrameMessagingReceived;
    Task ConnectAsync(MieEntity entity);

    // Task DisconnectAsync();
    Task PublishAsync(string configurationObject, string message, string mieId = "", bool isForTopMaster = false);
}
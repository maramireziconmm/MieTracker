using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Messaging;

namespace IconMM.Transit.MieTracker.Domain.Application.Messaging;

public interface IMessagingSubscriberFactoryUseCase
{
    Task<IMessagingClient> ExecuteAsync(MieEntity mieEntity);
}
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Messaging;

public interface IMessagingPublisherFactoryUseCase
{
    Task ExecuteAsync(string message, AdapterType adapterType, string configurationObject, string mieId = "",
        bool isForTopMaster = false);
}
using System.Collections.Concurrent;
using IconMM.Transit.MieTracker.Domain.Application.CtcMessage;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace IconMM.Transit.MieTracker.Application.CtcMessage;

public class HandleEstAgrupListUseCase : IHandleEstAgrupListUseCase
{
    private readonly IGetAllJourneyFromMieTrackingUseCase _getAllJourneyFromMieTrackingUseCase;
    private readonly ILogger<HandleEstAgrupListUseCase> _logger;
    private readonly IMessagingPublisherFactoryUseCase _messagingPublisherFactoryUseCase;
    private readonly IUpsertMultipleJourneyUseCase _upsertMultipleJourneyUseCase;

    public HandleEstAgrupListUseCase(
        IGetAllJourneyFromMieTrackingUseCase getAllJourneyFromMieTrackingUseCase,
        IUpsertMultipleJourneyUseCase upsertMultipleJourneyUseCase,
        ILogger<HandleEstAgrupListUseCase> logger,
        IMessagingPublisherFactoryUseCase messagingPublisherFactoryUseCase)
    {
        _getAllJourneyFromMieTrackingUseCase = getAllJourneyFromMieTrackingUseCase;
        _upsertMultipleJourneyUseCase = upsertMultipleJourneyUseCase;
        _logger = logger;
        _messagingPublisherFactoryUseCase = messagingPublisherFactoryUseCase;
    }

    public async Task ExecuteAsync(CtcMessageEntity message, MieEntity mieEntity)
    {
        if (message.EstAgrup?.EstElemList is null) return;

        // For each EstElem check if we have the line, then update it
        var entitiesToUpdate = new ConcurrentBag<JourneyEntity>();
        var currentJourneyRouteEntities = await _getAllJourneyFromMieTrackingUseCase.ExecuteAsync();

        // Extract mieEntity data to publish RabbitMQ message for each actions
        var adapterType =
            Enum.TryParse<AdapterType>(mieEntity.Settings[Setting.ClientProtocol], true,
                out var protocol)
                ? protocol
                : AdapterType.Mqtt;

        var configurationObject = mieEntity.Settings[Setting.ClientConfiguration];
        message.EventType = EventType.FRAME_METRO_MADRID_VA;

        foreach (var estElem in message.EstAgrup.EstElemList)
        {
            if (estElem.Tipo != 45) continue;

            // Find current journey
            var currentJourneyEntity = currentJourneyRouteEntities
                .FirstOrDefault(x => x.LineNemonic == estElem.Lin.ToString() &&
                                     x.VaNemonic == estElem.Nem);

            if (currentJourneyEntity is null) continue;

            currentJourneyEntity.CurrentVa = estElem.Est == 0 ? "" : estElem.Elem;
            entitiesToUpdate.Add(currentJourneyEntity);

            // Clone the object and select current EstElemList to publish a message
            var cloned = JsonConvert.DeserializeObject<CtcMessageEntity>(
                JsonConvert.SerializeObject(message));
            if (cloned!.EstAgrup is null)
                cloned.EstAgrup = new EstAgrupEntity
                {
                    Hora = DateTime.Now.ToString("HH:mm:ss")
                };

            cloned.EstAgrup.EstElemList = [estElem];

            await _messagingPublisherFactoryUseCase.ExecuteAsync(
                JsonConvert.SerializeObject(cloned),
                adapterType,
                configurationObject,
                mieEntity.Id
            );

            _logger.LogInformation("Va {VaName} from {DenoJourney} (line {Line}) switched to {Status}",
                estElem.Elem, currentJourneyEntity.Denomination, currentJourneyEntity.LineNemonic,
                estElem.Est == 0 ? "OFF" : "ON");
        }

        await _upsertMultipleJourneyUseCase.ExecuteAsync(entitiesToUpdate.ToList());
    }
}
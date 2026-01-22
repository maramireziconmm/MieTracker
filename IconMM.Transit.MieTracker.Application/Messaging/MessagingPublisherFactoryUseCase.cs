using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging.AmqpClient;
using IconMM.Transit.MieTracker.Domain.Messaging.Mqtt;

namespace IconMM.Transit.MieTracker.Application.Messaging;

public class MessagingPublisherFactoryUseCase : IMessagingPublisherFactoryUseCase
{
    private readonly IAmqpClient _amqpClient;
    private readonly IMqttClient _mqttClient;

    public MessagingPublisherFactoryUseCase(IMqttClient mqttClient, IAmqpClient amqpClient)
    {
        _mqttClient = mqttClient;
        _amqpClient = amqpClient;
    }

    public async Task ExecuteAsync(string message, AdapterType adapterType, string configurationObject,
        string mieId = "", bool isForTopMaster = false)
    {
        switch (adapterType)
        {
            case AdapterType.Mqtt:
                await _mqttClient.PublishAsync(configurationObject, message, mieId, isForTopMaster);
                break;
            case AdapterType.Amqp:
                await _amqpClient.PublishAsync(configurationObject, message, mieId, isForTopMaster);
                break;
            case AdapterType.Jms:
                // lógica JMS
                break;
            case AdapterType.Mie:
                // lógica MIE
                break;
            case AdapterType.Unknown:
                // lógica para caso desconocido
                break;
        }
    }
}
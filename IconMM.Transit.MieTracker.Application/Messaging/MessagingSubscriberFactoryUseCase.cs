using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.Mqtt;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Messaging;

public class MessagingSubscriberFactoryUseCase : IMessagingSubscriberFactoryUseCase
{
    private readonly ILogger<MessagingSubscriberFactoryUseCase> _logger;
    private readonly IMieTcpClient _mieTcpClient;
    private readonly IMqttClient _mqttClient;
    private readonly ISiaTcpClient _siaTcpClient;
    private readonly ISiaWebSocketClient _siaWebSocketClient;
    private readonly IWebSocketClient _webSocketClient;


    public MessagingSubscriberFactoryUseCase(IWebSocketClient webSocketClient,
        ISiaWebSocketClient siaWebSocketClient,
        ILogger<MessagingSubscriberFactoryUseCase> logger,
        IMqttClient mqttClient,
        ISiaTcpClient siaTcpClient,
        IMieTcpClient mieTcpClient)
    {
        _webSocketClient = webSocketClient;
        _siaWebSocketClient = siaWebSocketClient;
        _logger = logger;
        _mqttClient = mqttClient;
        _siaTcpClient = siaTcpClient;
        _mieTcpClient = mieTcpClient;
    }

    public Task<IMessagingClient> ExecuteAsync(MieEntity mieEntity)
    {
        var protocol = mieEntity.Settings[Setting.ConnectorProtocol];

        _logger.LogInformation("Protocol: {Protocol}", protocol);

        if (!Enum.TryParse<AdapterType>(protocol, true, out var protocoltype))
            protocoltype = AdapterType.Unknown;

        return protocoltype switch
        {
            AdapterType.Websocket => Task.FromResult<IMessagingClient>(_webSocketClient),
            AdapterType.SiaWebsocket => Task.FromResult<IMessagingClient>(_siaWebSocketClient),
            AdapterType.Amqp => throw new NotSupportedException($"Tipo de cliente desconocido: {protocoltype}"),
            AdapterType.Mqtt => Task.FromResult<IMessagingClient>(_mqttClient),
            AdapterType.SiaTcp => Task.FromResult<IMessagingClient>(_siaTcpClient),
            AdapterType.MieTcp => Task.FromResult<IMessagingClient>(_mieTcpClient),
            AdapterType.Jms => throw new NotSupportedException($"Tipo de cliente desconocido: {protocoltype}"),
            AdapterType.Mie => throw new NotSupportedException($"Tipo de cliente desconocido: {protocoltype}"),
            AdapterType.Unknown => throw new NotSupportedException(
                $"Tipo de cliente desconocido: {protocoltype}"),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
}
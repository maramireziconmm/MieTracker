using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.AmqpClient;
using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using IconMM.Transit.MieTracker.Infrastructure.Messaging.Amqp;
using IconMM.Transit.MieTracker.Infrastructure.Messaging.Metrics;
using IconMM.Transit.MieTracker.Infrastructure.Messaging.Tcp;
using IconMM.Transit.MieTracker.Infrastructure.Messaging.WebSocket;
using Microsoft.Extensions.DependencyInjection;
using MQTTnet;
using IMqttClient = IconMM.Transit.MieTracker.Domain.Messaging.Mqtt.IMqttClient;
using MqttClient = IconMM.Transit.MieTracker.Infrastructure.Messaging.Mqtt.MqttClient;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging;

public static class ServiceExtension
{
    public static IServiceCollection AddMessagingExtension(this IServiceCollection services)
    {
        services
            .AddSingleton<MqttClientFactory>()
            .AddSingleton<IMqttClient, MqttClient>()
            .AddSingleton<IAmqpClient, AmqpClient>()
            .AddSingleton<IMieTcpClient, MieTcpClient>()
            .AddSingleton<ISiaTcpClient, SiaTcpClient>()
            .AddTransient<ISiaWebSocketClient, SiaWebSocketClient>()
            .AddTransient<ISiaWebSocketServer, SiaWebSocketServer>()
            .AddTransient<IWebSocketClient, WebSocketClient>()
            .AddTransient<IWebSocketServer, WebSocketServer>()
            .AddTransient<IMieTcpServer, MieTcpServer>();

        // Metrics
        services.AddMessagingMetrics();

        services.AddChannels();

        return services;
    }

    public static IServiceCollection AddMieSimulatorMessagingExtension(this IServiceCollection services)
    {
        services
            // .AddSingleton<MqttClientFactory>()
            // .AddSingleton<IMqttClient, Infrastructure.Messaging.Mqtt.MqttClient>()
            // .AddSingleton<IAmqpClient, AmqpClient>()
            // .AddSingleton<IMieTcpClient, MieTcpClient>()
            // .AddSingleton<ISiaTcpClient, SiaTcpClient>()
            // .AddTransient<ISiaWebSocketClient, SiaWebSocketClient>()
            // .AddTransient<ISiaWebSocketServer, SiaWebSocketServer>()
            // .AddTransient<IWebSocketClient, WebSocketClient>()
            // .AddTransient<IWebSocketServer, WebSocketServer>()
            .AddTransient<IMieTcpServer, MieTcpServer>();

        // Metrics
        services.AddMessagingMetrics();

        services.AddChannels();

        return services;
    }

    private static void AddMessagingMetrics(this IServiceCollection services)
    {
        // Metrics
        services.AddSingleton<IMessagingMetrics, MessagingMetrics>();
    }

    private static void AddChannels(this IServiceCollection services)
    {
        var options = new BoundedChannelOptions(1_000)
        {
            SingleWriter = false,
            SingleReader = true,
            FullMode = BoundedChannelFullMode.DropOldest // Cuando el canal se llene se elimina el más viejo
        };

        var channel = Channel.CreateBounded<FrameEntity>(options);

        services.AddSingleton(channel);
        services.AddSingleton<ChannelWriter<FrameEntity>>(_ => channel.Writer);
        services.AddSingleton<ChannelReader<FrameEntity>>(_ => channel.Reader);
    }
}
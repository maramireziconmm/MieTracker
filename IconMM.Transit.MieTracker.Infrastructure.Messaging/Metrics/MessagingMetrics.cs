using System.Diagnostics.Metrics;
using IconMM.Transit.MieTracker.Domain.Messaging;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Metrics;

public class MessagingMetrics : IMessagingMetrics
{
    private static readonly Meter MieSimulatorMeter = new("MieSimulator.WebSocket");
    private static readonly Meter ConnectorMeter = new("Connector");

    private static readonly Counter<int> WebSocketServerStartCounter =
        MieSimulatorMeter.CreateCounter<int>("websocket_server_start_total");

    private static readonly Counter<int> WebSocketConnectionAcceptedCounter =
        MieSimulatorMeter.CreateCounter<int>("websocket_connection_accepted_total");

    private static readonly UpDownCounter<int> WebSocketConnectionsCurrent =
        MieSimulatorMeter.CreateUpDownCounter<int>("websocket_connections_current");

    private static readonly Counter<int> WebSocketConnectionClosedCounter =
        MieSimulatorMeter.CreateCounter<int>("websocket_connection_closed_total");

    private static readonly Histogram<double> WebSocketConnectionDurationSeconds =
        MieSimulatorMeter.CreateHistogram<double>("websocket_connection_duration_seconds");

    private static readonly Counter<int> WebSocketErrorsTotal =
        MieSimulatorMeter.CreateCounter<int>("websocket_errors_total");

    private static readonly Counter<int> WebSocketMessagesSentTotal =
        MieSimulatorMeter.CreateCounter<int>("websocket_messages_sent_total");

    private static readonly Counter<int> WebSocketMessagesReceivedTotal =
        ConnectorMeter.CreateCounter<int>("websocket_messages_received_total");

    private static readonly Counter<int> FramesCreatedTotal = ConnectorMeter.CreateCounter<int>("frames_created_total");

    private static readonly UpDownCounter<int> WebSocketClientConnections =
        ConnectorMeter.CreateUpDownCounter<int>("websocket_client_connections");

    public void IncrementWebSocketConnectionAccepted()
    {
        WebSocketConnectionAcceptedCounter.Add(1);
    }

    public void IncrementWebSocketConnectionsCurrent(int value)
    {
        WebSocketConnectionsCurrent.Add(value);
    }

    public void IncrementWebSocketConnectionClosed(string reason = "unknown")
    {
        WebSocketConnectionClosedCounter.Add(1, KeyValuePair.Create<string, object?>("reason", reason));
    }

    public void RecordWebSocketConnectionDuration(double seconds)
    {
        WebSocketConnectionDurationSeconds.Record(seconds);
    }

    public void IncrementWebSocketError(string type = "unknown")
    {
        WebSocketErrorsTotal.Add(1, KeyValuePair.Create<string, object?>("type", type));
    }

    public void IncrementWebSocketMessagesSent(int count = 1)
    {
        WebSocketMessagesSentTotal.Add(count);
    }

    public void IncrementWebSocketMessagesReceived(int count = 1)
    {
        WebSocketMessagesReceivedTotal.Add(count);
    }

    public void IncrementWebSocketClientConnected(string clientName, int count = 1)
    {
        WebSocketClientConnections.Add(count, KeyValuePair.Create("client_name", (object?)clientName));
    }

    // ---- MÉTODOS: ----

    public void IncrementWebSocketServerStart()
    {
        WebSocketServerStartCounter.Add(1);
    }

    public void IncrementFramesCreated(int count = 1)
    {
        FramesCreatedTotal.Add(count);
    }


    // ---- PARA AMPLIAR: ----
    // Añade aquí los métodos para futuros contadores/mediciones de otras áreas
    // Ejemplo:
    // public static void IncrementKafkaMessagePublished() { ... }
    // public static void IncrementRabbitMqMessageConsumed() { ... }

    // Constructor privado si quieres forzar sólo uso estático (pattern utilitario)
}
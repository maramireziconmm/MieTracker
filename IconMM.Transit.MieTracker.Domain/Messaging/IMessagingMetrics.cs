namespace IconMM.Transit.MieTracker.Domain.Messaging;

public interface IMessagingMetrics
{
    // void IncrementWebSocketServerStart();
    void IncrementWebSocketConnectionAccepted();
    void IncrementWebSocketConnectionsCurrent(int value);
    void IncrementWebSocketConnectionClosed(string reason = "unknown");
    void RecordWebSocketConnectionDuration(double seconds);
    void IncrementWebSocketError(string type = "unknown");
    void IncrementWebSocketMessagesSent(int count = 1);
    void IncrementWebSocketMessagesReceived(int count = 1);

    void IncrementWebSocketClientConnected(string clientName, int count = 1);
    // void IncrementFramesCreated(int count = 1);
}
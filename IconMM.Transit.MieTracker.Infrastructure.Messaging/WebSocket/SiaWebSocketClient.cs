using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Websocket.Client;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.WebSocket;

public class SiaWebSocketClient : ISiaWebSocketClient
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly ConcurrentDictionary<Uri, bool> _everConnected = new();
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly ILogger<SiaWebSocketClient> _logger;
    private readonly IMessagingMetrics _metrics;
    private readonly ConcurrentDictionary<Uri, IWebsocketClient> _siawebsocketClients = new();
    private readonly ConcurrentDictionary<Uri, bool> _wasMarkedAsDisconnected = new();
    private readonly ChannelWriter<FrameEntity?> _writer;
    private bool _dataRequest;
    private bool _eventSubscription;
    private bool _objectSubscription;

    private WebsocketClient? _siawebsocketClient;
    private bool _startComunication;
    private TaskCompletionSource<bool>? _waitingAck;
    private readonly int _cacheMinutes;


    public SiaWebSocketClient(ILogger<SiaWebSocketClient> logger
        , IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase,
        IMessagingMetrics metrics, ChannelWriter<FrameEntity?> writer,
        IConfiguration configuration)
    {
        _logger = logger;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        _metrics = metrics;
        _writer = writer;
        _startComunication = false;
        _objectSubscription = false;
        _dataRequest = false;
        _eventSubscription = false;
        int.TryParse(configuration["Cache:SiaWebSocketExpirationConnection"] 
                     ?? configuration["Cache:BaseExpirationInMinutes"]!, out _cacheMinutes);
    }

    public async Task ConnectAsync(MieEntity entity)
    {
        var websocketConfig =
            JsonConvert.DeserializeObject<MessagingConfigDto>(entity.Settings[Setting.ConnectorConfiguration]);

        if (websocketConfig is null) return;

        var uris = websocketConfig.Uris;
        var siaSender = websocketConfig.Sender;
        var siaReceiver = websocketConfig.Receiver;
        var events = websocketConfig.Events;

        if (uris.Length == 0) return;

        if (siaSender is null || siaReceiver is null) return;

        var startTasks = new List<Task>();
        foreach (var uriText in uris)
        {
            if (!Uri.TryCreate(uriText, UriKind.Absolute, out var uri))
            {
                _logger.LogError("Configuración WebSocket inválida (Uri): '{Uri}'", uriText);
                continue;
            }

            //hacemos la primera conexión, apartir de aqui empieza la negociacion
            var client = await RetrieveWebsocketConnection(uri, entity.Id);
            _siawebsocketClients[uri] = client;
            _everConnected[uri] = false;
            _wasMarkedAsDisconnected[uri] = false;

            client.ReconnectionHappened.Subscribe(info =>
            {
                var wasEver = _everConnected.TryGetValue(uri, out var ever) && ever;

                if (!wasEver)
                {
                    _logger.LogInformation("Connected! ({Uri})", uri);
                    _everConnected[uri] = true;
                }
                else
                {
                    _logger.LogInformation("Reconnected ({Type}) ({Uri})", info.Type, uri);
                }

                _metrics.IncrementWebSocketClientConnected(entity.Id);
                _wasMarkedAsDisconnected[uri] = false;

                _ = Task.Run(() => SiaNegotiateConnectionAsync(client, siaSender, siaReceiver, events));
            });
            // Desconexión
            client.DisconnectionHappened.Subscribe(info =>
            {
                var wasEver = _everConnected.TryGetValue(uri, out var ever) && ever;

                if (wasEver)
                    _logger.LogWarning(info.Exception, "Lost connection (after being connected) ({Uri})", uri);
                else
                    _logger.LogError(info.Exception, "Failed to connect to {WebSocketUri}", uri);

                // Evitar doble conteo si ya marcamos desconexión para esta URI
                if (_wasMarkedAsDisconnected.TryGetValue(uri, out var already) && already) return;
                _metrics.IncrementWebSocketClientConnected(entity.Id, -1);
                _wasMarkedAsDisconnected[uri] = true;
            });

            client.MessageReceived.Subscribe(async msg =>
            {
                if (msg is { MessageType: WebSocketMessageType.Binary, Binary.Length: > 0 })
                {
                    var bytes = msg.Binary;

                    switch (msg.Binary[0])
                    {
                        case (int)EventType.FRAME_SIA_ACK:
                            if (VerifyAck(bytes))
                            {
                                _logger.LogInformation("ACK recibido [Evento 18] y correcto");
                                _metrics.IncrementWebSocketMessagesReceived();
                                _waitingAck?.TrySetResult(true);
                                if (_objectSubscription && !_dataRequest) _dataRequest = true;
                                if (_eventSubscription && !_objectSubscription) _objectSubscription = true;
                                if (_startComunication && !_eventSubscription) _eventSubscription = true;
                                if (!_startComunication) _startComunication = true;
                            }

                            break;
                        default:
                            _logger.LogInformation("Mensaje recibido [Evento {EventType}]",
                                msg.Binary[0]);
                            break;
                    }

                    return;
                }

                var frameEntity = new FrameEntity
                {
                    //Content = cleaned.ToString(),
                    Content = msg.Text,
                    MieId = entity.Id,
                    ClientName = Enum.TryParse<ClientName>(
                        entity.Settings[Setting.ClientName],
                        true,
                        out var clientName)
                        ? clientName
                        : ClientName.Unknown
                };


                await _writer.WriteAsync(frameEntity);
                _metrics.IncrementWebSocketMessagesReceived();
                _logger.LogInformation("Mensaje recibido {Msg}", msg.Text);
            });


            startTasks.Add(client.Start());

            await client.Start();

            //await SiaNegotiateConnectionAsync(client,siaSender, siaReceiver,events);
        }
    }

    public Task PublishAsync(string configurationObject, string message, string mieId = "", bool isForTopMaster = false)
    {
        throw new NotImplementedException();
    }

    public event EventHandler<FrameEntity>? OnFrameMessagingReceived;

    public Task DisconnectAsync()
    {
        throw new NotImplementedException();
    }

    private async Task SiaNegotiateConnectionAsync(WebsocketClient client, string siaSender, string siaReceiver,
        int[] events)
    {
        //inicio de la comunicación
        _logger.LogInformation("Iniciando la comunicación");
        var start = EventGenerator.StartCommunicationMessage(siaSender, siaReceiver);
        await SendAndWaitAckAsync(start, client);

        //suscripcion a eventos
        _logger.LogInformation("Iniciando la suscripcion");
        var siaSubscriptionEventMessage = EventGenerator.SiaSubscriptionEventMessage(siaSender, siaReceiver, events);
        await SendAndWaitAckAsync(siaSubscriptionEventMessage, client);

        _logger.LogInformation("Iniciando la suscripcion a objetos");
        var siaSubscriptionObjectMessage =
            EventGenerator.SiaSubscriptionObjectMessage(siaSender, siaReceiver, "17000");
        await SendAndWaitAckAsync(siaSubscriptionObjectMessage, client);

        _logger.LogInformation("Iniciando la suscripcion a datos");
        var dataRequestMessage = EventGenerator.DataRequestMessage(siaSender, siaReceiver, 1);
        await SendAndWaitAckAsync(dataRequestMessage, client);
    }

    private static bool VerifyAck(byte[] frame)
    {
        var type = AckValidator.FrameType(frame);
        var size = AckValidator.FrameSize(frame);
        return (EventType)type == EventType.FRAME_SIA_ACK && size == 24;
    }

    private async Task<WebsocketClient> RetrieveWebsocketConnection(Uri uri, string mieId)
    {
        var cacheKey = $"cacheKey_SiaWebsocket_Client {mieId}::{uri}";
        var client = await _getCachedDataByKeyUseCase.ExecuteAsync<WebsocketClient>(cacheKey);
        if (client is { NativeClient.State: WebSocketState.Open }) return client;

        _siawebsocketClient = new WebsocketClient(uri)
        {
            IsReconnectionEnabled = true,
            ReconnectTimeout = TimeSpan.FromSeconds(10),
            ErrorReconnectTimeout = TimeSpan.FromSeconds(5)
        };

        await _addDataToMemoryCacheUseCase.ExecuteAsync(cacheKey, _siawebsocketClient, _cacheMinutes);

        return _siawebsocketClient;
    }

    private async Task SendAndWaitAckAsync(byte[] message, WebsocketClient client)
    {
        _waitingAck = new TaskCompletionSource<bool>();

        client.Send(message);

        await _waitingAck.Task;
    }
}
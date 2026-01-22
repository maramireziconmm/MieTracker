using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Threading.Channels;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Websocket.Client;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.WebSocket;

public class WebSocketClient : IWebSocketClient
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly ILogger _auditLogger;
    private readonly ConcurrentDictionary<Uri, bool> _everConnected = new();
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly ILogger<WebSocketClient> _logger;
    private readonly IMessagingMetrics _metrics;
    private readonly ConcurrentDictionary<Uri, bool> _wasMarkedAsDisconnected = new();
    private readonly ConcurrentDictionary<Uri, IWebsocketClient> _websocketClients = new();
    private readonly ChannelWriter<FrameEntity?> _writer;
    private WebsocketClient? _websocketClient;
    private readonly int _cacheMinutes;

    public WebSocketClient(ILogger<WebSocketClient> logger,
        ILoggerFactory loggerFactory,
        IMessagingMetrics metrics,
        ChannelWriter<FrameEntity?> writer,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase,
        IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase,
        IConfiguration configuration)
    {
        _logger = logger;
        _metrics = metrics;
        _writer = writer;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        _auditLogger = loggerFactory.CreateLogger("Audit");
        int.TryParse(configuration["Cache:WebSocketExpirationConnection"] 
                     ?? configuration["Cache:BaseExpirationInMinutes"]!, out _cacheMinutes);
    }


    public async Task ConnectAsync(MieEntity entity)
    {
        var websocketConfig =
            JsonConvert.DeserializeObject<MessagingConfigDto>(entity.Settings[Setting.ConnectorConfiguration]);

        if (websocketConfig is null) return;

        var uris = websocketConfig.Uris;


        if (uris.Length == 0)
        {
            _logger.LogError("No se encontraron URIs en la configuración.");
            return;
        }

        var startTasks = new List<Task>(); // para arrancar todos en paralelo y esperar al final

        foreach (var uriText in uris)
        {
            if (!Uri.TryCreate(uriText, UriKind.Absolute, out var uri))
            {
                _logger.LogError("Configuración WebSocket inválida (Uri): '{Uri}'",  uriText);
                continue;
            }

            //cambiamos lo necesario para negociacion
            var client = await RetrieveWebsocketConnection(uri, entity.Id);
            _websocketClients[uri] = client;

            _everConnected[uri] = false;
            _wasMarkedAsDisconnected[uri] = false;

            client.ReconnectionHappened.Subscribe(info =>
            {
                var wasEver = _everConnected.TryGetValue(uri, out var ever) && ever;

                if (!wasEver)
                {
                    _logger.LogInformation("Connected! ({Uri})",  uri);
                    _everConnected[uri] = true;
                }
                else
                {
                    _logger.LogInformation("Reconnected ({Type}) ({Uri})",  info.Type, uri);
                }

                _metrics.IncrementWebSocketClientConnected(entity.Id);
                _wasMarkedAsDisconnected[uri] = false;
            });

            // Desconexión
            client.DisconnectionHappened.Subscribe(info =>
            {
                var wasEver = _everConnected.TryGetValue(uri, out var ever) && ever;

                if (wasEver)
                    _logger.LogWarning(info.Exception,
                        "Lost connection (after being connected) ({Uri})",
                         uri
                    );
                else
                    _logger.LogError(info.Exception,
                        "Failed to connect to {WebSocketUri}",
                         uri
                    );

                // Evitar doble conteo si ya marcamos desconexión para esta URI
                if (_wasMarkedAsDisconnected.TryGetValue(uri, out var already) && already) return;

                _metrics.IncrementWebSocketClientConnected(entity.Id, -1);
                _wasMarkedAsDisconnected[uri] = true;
            });

            // Mensajes recibidos
            client.MessageReceived.Subscribe(msg =>
            {
                if (string.IsNullOrEmpty(msg.Text)) return;

                _auditLogger.LogInformation("[RAW_FRAME] {Frame}", msg.Text);

                var frameEntity = new FrameEntity
                {
                    Content = msg.Text,
                    MieId = entity.Id,
                    ClientName = Enum.TryParse<ClientName>(entity.Settings[Setting.ClientName],
                        true, out var clientName)
                        ? clientName
                        : ClientName.Unknown
                };

                // Con DropOldest, WriteAsync/TryWrite siempre “entra” (tirará el más viejo si está llena)
                _writer.TryWrite(frameEntity);

                // _auditLogger.LogInformation("[DOMAIN_FRAME] {Frame}", JsonConvert.SerializeObject(frameEntity));
                _auditLogger.LogInformation("[DOMAIN_FRAME] {Frame}", frameEntity);

                _metrics.IncrementWebSocketMessagesReceived();
            });

            startTasks.Add(client.Start());
        }
    }

    public Task PublishAsync(string configurationObject, string message, string mieId, bool isForTopMaster = false)
    {
        throw new NotImplementedException();
    }


    public Task DisconnectAsync()
    {
        throw new NotImplementedException();
    }

    private async Task<WebsocketClient> RetrieveWebsocketConnection(Uri uri, string mieId)
    {
        var cacheKey = $"cacheKey_Websocket_Client {mieId}";
        var client = await _getCachedDataByKeyUseCase.ExecuteAsync<WebsocketClient>(cacheKey);
        if (client is { NativeClient.State: WebSocketState.Open }) return client;

        _websocketClient = new WebsocketClient(uri)
        {
            IsReconnectionEnabled = true,
            ReconnectTimeout = TimeSpan.FromSeconds(10),
            ErrorReconnectTimeout = TimeSpan.FromSeconds(5)
        };
        await _addDataToMemoryCacheUseCase.ExecuteAsync(cacheKey, _websocketClient, _cacheMinutes);

        return _websocketClient;
    }
}
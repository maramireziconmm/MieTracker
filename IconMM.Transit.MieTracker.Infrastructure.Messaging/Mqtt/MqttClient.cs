using System.Text;
using System.Threading.Channels;
using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;
using IconMM.Transit.MieTracker.Domain.Entities.Mmad;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Enums;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Mapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Diagnostics.Logger;
using MQTTnet.Formatter;
using MQTTnet.Implementations;
using Newtonsoft.Json;
using IMqttClient = IconMM.Transit.MieTracker.Domain.Messaging.Mqtt.IMqttClient;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Mqtt;

public class MqttClient : IMqttClient
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly int _cacheMinutes;

    private readonly JsonSerializerSettings _jsonSerializerSettings = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        DefaultValueHandling = DefaultValueHandling.Ignore
    };

    private readonly ILogger<MqttClient> _logger;
    private readonly ChannelWriter<FrameEntity?> _writer;

    public MqttClient(ILogger<MqttClient> logger,
        IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase,
        ChannelWriter<FrameEntity?> writer, IConfiguration configuration)
    {
        _logger = logger;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        _writer = writer;
        int.TryParse(configuration["Cache:MqttExpirationConnection"] 
                     ?? configuration["Cache:BaseExpirationInMinutes"]!, out _cacheMinutes);
    }


    public async Task ConnectAsync(MieEntity entity)
    {
        var mqttConfig =
            JsonConvert.DeserializeObject<MessagingConfigDto>(entity.Settings[Setting.ConnectorConfiguration]);

        if (mqttConfig is null)
        {
            _logger.LogError("Error parsing MQTT configuration.");
            return;
        }

        var mqttClient = await RetrieveRabbitConnection(mqttConfig, entity.Id);

        // Lógica para suscribirse al topic
        mqttClient.ApplicationMessageReceivedAsync += async e =>
        {
            _logger.LogInformation("Message received via MQTT on topic {Topic}", e.ApplicationMessage.Topic);

            var message = e.ApplicationMessage.ConvertPayloadToString();

            try
            {
                var ctcMessage = new FrameEntity
                {
                    Content = message,
                    MieId = entity.Id,
                    ClientName = Enum.TryParse<ClientName>(entity.Settings[Setting.ClientName],
                        true, out var clientName)
                        ? clientName
                        : ClientName.Unknown
                };


                await _writer.WriteAsync(ctcMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deserializing FrameEntity");
            }

            await Task.CompletedTask;
        };

        mqttClient.DisconnectedAsync += e =>
        {
            _logger.LogInformation($"Disconnected. Reason: {e.Reason}");
            return Task.CompletedTask;
        };


        await mqttClient.SubscribeAsync(mqttConfig.TopicToSubscribe);
        _logger.LogInformation("Subscription completed to topic {Topic}", mqttConfig.TopicToSubscribe);
    }

    public async Task PublishAsync(string configurationObject, string message, string mieId = "",
        bool isForTopMaster = false)
    {
        if (string.IsNullOrEmpty(mieId))
        {
            _logger.LogError("Error while publishing the message. Mie ID is null");
            return;
        }

        var mqttConfig = JsonConvert.DeserializeObject<MessagingConfigDto>(configurationObject);
        if (mqttConfig is null)
        {
            _logger.LogError("Error while serializing MQTT configuration.");
            return;
        }

        try
        {
            switch (mqttConfig.MessageTypeFormat)
            {
                case MessageTypeFormatEnum.AdifMie:
                    var mieMessageEntity = JsonConvert.DeserializeObject<MieMessageEntity>(message);
                    var adifDto = mieMessageEntity?.ToAdifDto();
                    message = JsonConvert.SerializeObject(adifDto);

                    if (mieMessageEntity is null || string.IsNullOrEmpty(message) || adifDto is null)
                    {
                        _logger.LogError("Error parsing message to SiaEntity/MieMessageEntity");
                        break;
                    }

                    _logger.LogInformation("Event: {Event}", mieMessageEntity.Event);

                    mqttConfig.TopicToPublish = isForTopMaster
                        ? $"{mqttConfig.TopicToPublish}.60.{adifDto.EventSe!.Nemonic}"
                        : $"{mqttConfig.TopicToPublish}.{mieMessageEntity.StationNemonic}.{adifDto.EventSe!.Nemonic}";

                    break;

                case MessageTypeFormatEnum.Sia:
                    var siaEntity = new SiaEntity(Encoding.ASCII.GetBytes(message));

                    // Transform SiaMessage to TrainMovementDto
                    message = JsonConvert.SerializeObject(siaEntity.ToSiaDto(), _jsonSerializerSettings);

                    if (string.IsNullOrEmpty(message))
                    {
                        _logger.LogWarning("Error parsing message to SiaEntity/MieMessageEntity");
                        break;
                    }

                    _logger.LogInformation("Event: {Event}", siaEntity.Event);

                    switch (siaEntity.Event)
                    {
                        case EventType.FRAME_SIA_APROXIMACION:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.Aproximacion";
                            break;
                        case EventType.FRAME_SIA_ESTACIONAMIENTO:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.Estacionamiento";
                            break;
                        case EventType.FRAME_SIA_SALIDA:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.Salida";
                            break;
                        case EventType.FRAME_SIA_ANULACION:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.Anulacion";
                            break;
                        case EventType.FRAME_SIA_CAMBIO_NUMERO:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.CambioNumero";
                            break;
                        case EventType.FRAME_SIA_PREANUNCIO:
                            mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{siaEntity.Tn}.Preanuncio";
                            break;

                        default:
                            _logger.LogWarning("Unsupported event type: {EventType}",
                                siaEntity.Event);
                            return;
                    }

                    break;

                case MessageTypeFormatEnum.Mmad:
                    var ctcSeEntity = JsonConvert.DeserializeObject<CtcMessageEntity>(message, _jsonSerializerSettings);
                    if (ctcSeEntity is null)
                    {
                        _logger.LogWarning("Error parsing message to CtcSeEntity");
                        break;
                    }

                    mqttConfig.TopicToPublish = $"{mqttConfig.TopicToPublish}.{ctcSeEntity.EventType}";

                    message = JsonConvert.SerializeObject(ctcSeEntity.ToMmadDto());

                    break;

                default:
                    _logger.LogWarning(
                        "Unsupported message type format: {MessageTypeFormat}. Message will be sent as is.",
                        mqttConfig.MessageTypeFormat);
                    break;
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error serializing message");
        }

        var mqttClient = await RetrieveRabbitConnection(mqttConfig, mieId);

        var mqttMessage = new MqttApplicationMessageBuilder()
            .WithTopic(mqttConfig.TopicToPublish)
            .WithPayload(message)
            .Build();

        await mqttClient.PublishAsync(mqttMessage);
        _logger.LogInformation("Message published via MQTT in topic {Topic}", mqttConfig.TopicToPublish);
    }

    private async Task<MQTTnet.IMqttClient> RetrieveRabbitConnection(MessagingConfigDto messagingConfig, string mieId)
    {
        // Usa el factory/cache para conseguir (o crear) el cliente MQTT
        var cacheKey = $"MQTT_{mieId}_{messagingConfig.Host}_{messagingConfig.Port}";
        var client = await _getCachedDataByKeyUseCase.ExecuteAsync<MQTTnet.IMqttClient>(cacheKey);
        if (client is { IsConnected: true }) return client;

        var logger = new MqttNetEventLogger();
        var adapterFactory = new MqttClientAdapterFactory();
        var newClient = new MQTTnet.MqttClient(adapterFactory, logger);

        var userName = Crypto.DecipherIcon(messagingConfig.Username);
        var pass = Crypto.DecipherIcon(messagingConfig.Password);

        // Configure Vhost 
        if (!string.IsNullOrEmpty(messagingConfig.Vhost)) userName = $"{messagingConfig.Vhost}:{userName}";

        // Prepara las opciones de conexión usando la URI
        var builder = new MqttClientOptionsBuilder()
            .WithTcpServer(messagingConfig.Host, messagingConfig.Port)
            .WithCredentials(userName, pass)
            .WithProtocolVersion(MqttProtocolVersion.V311)
            .WithCleanSession();

        var options = builder.Build();

        // Conecta solo si hace falta
        await newClient.ConnectAsync(options, CancellationToken.None);
        await _addDataToMemoryCacheUseCase.ExecuteAsync(cacheKey, newClient, _cacheMinutes);
        return newClient;
    }
}
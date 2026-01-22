using System.Net.Sockets;
using System.Text;
using IconMM.Artifact.CoreDomainComponents.Utils;
using IconMM.Transit.MieTracker.Domain.Application.MemoryCache;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Messaging.AmqpClient;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Dto;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Enums;
using IconMM.Transit.MieTracker.Infrastructure.Messaging._Mapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace IconMM.Transit.MieTracker.Infrastructure.Messaging.Amqp;

public class AmqpClient : IAmqpClient
{
    private readonly IAddDataToMemoryCacheUseCase _addDataToMemoryCacheUseCase;
    private readonly IGetCachedDataByKeyUseCase _getCachedDataByKeyUseCase;
    private readonly ILogger<AmqpClient> _logger;
    private readonly int _cacheExpirationInMinutes;

    public AmqpClient(ILogger<AmqpClient> logger,
        IAddDataToMemoryCacheUseCase addDataToMemoryCacheUseCase,
        IGetCachedDataByKeyUseCase getCachedDataByKeyUseCase, IConfiguration config)
    {
        _logger = logger;
        _addDataToMemoryCacheUseCase = addDataToMemoryCacheUseCase;
        _getCachedDataByKeyUseCase = getCachedDataByKeyUseCase;
        int.TryParse(config["Cache:AmqpExpirationConnection"] 
                     ?? config["Cache:BaseExpirationInMinutes"]!, out _cacheExpirationInMinutes);
    }

    public async Task ConnectAsync(MieEntity entity)
    {
        var amqpConfig = JsonConvert
            .DeserializeObject<MessagingConfigDto>(entity.Settings[Setting.ConnectorConfiguration]);
        if (amqpConfig is null)
        {
            _logger.LogError("Error al parsear la configuración de AMQP.");
            return;
        }

        await RetrieveConnection(amqpConfig, entity.Id);
    }

    public async Task PublishAsync(string configurationObject, string message, string mieId = "",
        bool isForTopMaster = false)
    {
        var amqpConfig = JsonConvert.DeserializeObject<MessagingConfigDto>(configurationObject);
        if (amqpConfig is null)
        {
            _logger.LogError("Error al parsear la configuración de AMQP.");
            return;
        }

        var connection = await RetrieveConnection(amqpConfig, mieId);
        if (connection is null) return;

        using var channel = connection.CreateModel();

        // Declare exchange
        channel.ExchangeDeclare(
            amqpConfig.Exchange,
            amqpConfig.ExchangeType.ToLower() switch
            {
                "direct" => ExchangeType.Direct,
                "fanout" => ExchangeType.Fanout,
                "topic" => ExchangeType.Topic,
                "headers" => ExchangeType.Headers,
                _ => ExchangeType.Direct
            },
            amqpConfig.ExchangeDurable
        );

        var body = "";

        switch (amqpConfig.MessageTypeFormat)
        {
            case MessageTypeFormatEnum.Sia:
            {
                var siaEntity = new SiaEntity(Encoding.ASCII.GetBytes(message));

                // Transform SiaMessage to TrainMovementDto
                var siaDto = siaEntity.ToSiaDto();
                if (siaDto is null)
                    message = JsonConvert.SerializeObject(siaEntity.ToSiaDto());

                if (string.IsNullOrEmpty(message))
                {
                    _logger.LogWarning("Error parsing message to SiaEntity");
                    break;
                }

                _logger.LogInformation("Sia Event to publish: {Event}", siaEntity.Event);

                amqpConfig.TopicToPublish = $"{amqpConfig.TopicToPublish}.{siaEntity.Tn}.{siaEntity.Event switch {
                        EventType.FRAME_SIA_APROXIMACION => "Aproximacion",
                        EventType.FRAME_SIA_ESTACIONAMIENTO => "Estacionamiento",
                        EventType.FRAME_SIA_SALIDA => "Salida",
                        EventType.FRAME_SIA_ANULACION => "Anulacion",
                        EventType.FRAME_SIA_CAMBIO_NUMERO => "CambioNumero",
                        EventType.FRAME_SIA_PREANUNCIO => "Preanuncio",
                        _ => siaEntity.Event
                    }
                }";
                break;
            }

            default:
                _logger.LogWarning(
                    "Unsupported message type format: {MessageTypeFormat}. Message will be sent as is.", 
                    amqpConfig.MessageTypeFormat);
                break;
        }

        channel.BasicPublish(
            amqpConfig.Exchange,
            amqpConfig.TopicToPublish,
            null,
            Encoding.UTF8.GetBytes(body)
        );

        _logger.LogInformation(
            "Message published successfully on exchange {Exchange} with routingKey: {RoutingKey}",
            amqpConfig.Exchange, amqpConfig.TopicToPublish);
    }

    public Task DisconnectAsync()
    {
        throw new NotImplementedException();
    }

    private async Task<IConnection?> RetrieveConnection(MessagingConfigDto config, string mieId)
    {
        var cacheKey = $"cacheKey_AMQP_{mieId}_{config.Host}_{config.Port}";
        var connection = await _getCachedDataByKeyUseCase.ExecuteAsync<IConnection>(cacheKey);
        if (connection is { IsOpen: true }) return connection;

        var factory = new ConnectionFactory
        {
            HostName = config.Host,
            Port = config.Port,
            UserName = Crypto.DecipherIcon(config.Username),
            Password = Crypto.DecipherIcon(config.Password),
            VirtualHost = config.Vhost,
            RequestedConnectionTimeout = TimeSpan.FromSeconds(10),
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
            RequestedHeartbeat = TimeSpan.FromSeconds(30),
            TopologyRecoveryEnabled = true,
            AutomaticRecoveryEnabled = true
        };

        try
        {
            connection = factory.CreateConnection();
            await _addDataToMemoryCacheUseCase.ExecuteAsync(cacheKey, connection, _cacheExpirationInMinutes);

            connection.ConnectionShutdown += (_, args) =>
            {
                if (!args.Initiator.Equals(ShutdownInitiator.Application))
                    _logger.LogWarning("Connection closed unexpectedly. Consider checking network, " +
                                       "broker availability, or credentials.");
            };
            return connection;
        }
        catch (BrokerUnreachableException ex)
        {
            _logger.LogError(ex,
                "RabbitMQ Broker unreachable: {Message}. Verify hostname and port.", ex.Message);
            return null;
        }
        catch (AuthenticationFailureException ex)
        {
            _logger.LogError(ex,
                "RabbitMQ Authentication failed: {Message}. Check username and password.", ex.Message);
            return null;
        }
        catch (SocketException ex)
        {
            _logger.LogError(ex,
                "Network issue when connecting to RabbitMQ: {Message}. Check network settings.", ex.Message);
            return null;
        }
        catch (TimeoutException ex)
        {
            _logger.LogError(ex,
                "Timeout connecting to RabbitMQ: {Message}. Consider increasing the timeout.", ex.Message);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error during RabbitMQ connection: {Message}", ex.Message);
            return null;
        }
    }
}
using System.Text.Json;
using Artifact.Transit.MieTrackingDomainComponents.Entities.TrainMovement;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using MQTTnet;
using MQTTnet.Diagnostics.Logger;
using MQTTnet.Formatter;
using MQTTnet.Implementations;
using MQTTnet.Protocol;

namespace IconMM.Transit.MieTracker.Benchmarks.OcupacionesBench;

[MemoryDiagnoser]
[SimpleJob(RunStrategy.Monitoring, 0, 0, 1, 4000)]
public class OcupacionesBenchmark
{
    private readonly string[] _cvPool =
    [
        "1", "2", "3", "4", "4954", "4956", "6", "8", "A1", "A10", "A11", "A12", "A13", "A14", "A15", "A16", "A17",
        "A2", "A3", "A4", "A5", "A6", "A7", "A8", "A9", "C16", "C17", "C6", "E'1", "E'3", "E1", "E2", "E3", "E4",
        "TOP1O", "TOP2O", "TOP3O", "TOP4OA"
    ];

    private IMqttClient _client = null!;

    private int _cvIndex;
    private JsonSerializerOptions _jsonOptions = null!;
    private int _messageCounter;

    private TrainMovementEntity _msg = null!;
    [Params("192.168.60.162")] public string BrokerHost { get; set; } = "192.168.60.162";

    [Params(1883)] public int BrokerPort { get; set; } = 1883;

    [Params("MieTracking-TopMaster/60/O")] public string Topic { get; set; } = "MieTracking-TopMaster/60/O";

    [Params(MqttQualityOfServiceLevel.AtMostOnce)]
    public MqttQualityOfServiceLevel Qos { get; set; } = MqttQualityOfServiceLevel.AtMostOnce;

    [GlobalSetup]
    public async Task GlobalSetup()
    {
        _messageCounter = 0;

        _msg = new TrainMovementEntity
        {
            ServiceAction = null,
            ControlSystem = new ControlSystemEntity { Value = "MIE" },
            EventSe = new EventSeEntity { Nemonic = "O", Denomination = "", Code = "" },
            Service = new ServiceEntity { Code = "02692", CodeMie = "1_02692_125:11:19" },
            ControlPoint = new ControlPointEntity { Code = "11208" },
            Movement = new MovementEntity { Direction = "1", Cv = "E4", Event = null, Line = "" },
            CtcTrainRegistration = null,
            CtcTrainUnRegistration = null
        };

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = null
        };

        var logger = new MqttNetEventLogger();
        var adapterFactory = new MqttClientAdapterFactory();
        _client = new MqttClient(adapterFactory, logger);

        _client.ConnectedAsync += e =>
        {
            Console.WriteLine($"[MQTT] Connected: {BrokerHost}:{BrokerPort}");
            return Task.CompletedTask;
        };

        _client.DisconnectedAsync += e =>
        {
            Console.WriteLine($"[MQTT] Disconnected: {e.Reason}");
            return Task.CompletedTask;
        };


        var builder = new MqttClientOptionsBuilder()
            .WithTcpServer(BrokerHost, BrokerPort)
            .WithClientId($"bench-{Guid.NewGuid():N}")
            .WithCredentials("MieTracking:administrador", "Iconmm2k8")
            .WithProtocolVersion(MqttProtocolVersion.V310)
            .WithCleanSession();

        var options = builder.Build();

        await _client.ConnectAsync(options, CancellationToken.None);
        Console.WriteLine("[SETUP] Inicio del benchmark. Contador a 0.");
    }

    [GlobalCleanup]
    public async Task GlobalCleanup()
    {
        Console.WriteLine($"[CLEANUP] Total mensajes enviados exitosamente: {_messageCounter}");

        if (_client.IsConnected)
            await _client.DisconnectAsync(new MqttClientDisconnectOptions());
    }

    private string NextCv()
    {
        var i = _cvIndex++;
        return _cvPool[i % _cvPool.Length];
    }

    [Benchmark]
    public async Task SerializeAndPublishMqtt()
    {
        if (!_client.IsConnected)
            throw new InvalidOperationException("MQTT client not connected.");

        _msg.Movement.Cv = NextCv();
        var payload = JsonSerializer.SerializeToUtf8Bytes(_msg, _jsonOptions);

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(Topic)
            .WithPayload(payload)
            .WithQualityOfServiceLevel(Qos)
            .WithRetainFlag(false)
            .WithMessageExpiryInterval(300)
            .Build();

        await _client.PublishAsync(message, CancellationToken.None);

        _messageCounter++;
    }
}
using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Application.Init;

public class InitMieSimulatorUseCase : IInitMieSimulatorUseCase
{
    private readonly string _simulatorType;

    // private readonly IStartWebSocketServerUseCase _startWebSocketServerUseCase;
    // private readonly IStartSiaWebSocketServerUseCase _startSiaWebSocketServerUseCase;
    private readonly IStartMieTcpClientServerUseCase _startMieTcpClientServerUseCase;

    public InitMieSimulatorUseCase(IConfiguration config,
        // IStartWebSocketServerUseCase startWebSocketServerUseCase,
        // IStartSiaWebSocketServerUseCase startSiaWebSocketServerUseCase, 
        IStartMieTcpClientServerUseCase startMieTcpClientServerUseCase)
    {
        // _startWebSocketServerUseCase = startWebSocketServerUseCase;
        // _startSiaWebSocketServerUseCase = startSiaWebSocketServerUseCase;
        _startMieTcpClientServerUseCase = startMieTcpClientServerUseCase;

        // Simulator type (WebSocket, MieSocket)
        _simulatorType = config["SimulatorType"]!.ToLower();
    }

    public Task ExecuteAsync()
    {
        switch (_simulatorType)
        {
            case "websocket":
                // _ = Task.Run(() => _startWebSocketServerUseCase.ExecuteAsync());
                break;

            case "siawebsocket":
                // _ = Task.Run(() => _startSiaWebSocketServerUseCase.ExecuteAsync());
                break;

            case "siatcp":
                // _ = Task.Run(() => _siaTcpServer.ExecuteAsync());
                break;

            case "mietcpclient":
                _ = Task.Run(() => _startMieTcpClientServerUseCase.ExecuteAsync());
                break;

            // case "ctcv2":
            //     _ = Task.Run(() => _ctcv2WebSocketServerUseCase.ExecuteAsync());
            //     break;
        }

        return Task.CompletedTask;
    }
}
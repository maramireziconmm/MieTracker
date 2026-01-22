using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Messaging;

public class StartWebSocketServerUseCase : IStartWebSocketServerUseCase
{
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly string _fakeDataPath;
    private readonly ILogger<StartWebSocketServerUseCase> _logger;
    private readonly double _timeBetweenPublishesInSeconds;
    private readonly int _webSocketPort;
    private readonly IWebSocketServer _webSocketServer;
    private bool _isServerOnline;

    // --- Métrica de tasa (msg/s)
    private long _processedThisSecond;

    public StartWebSocketServerUseCase(IConfiguration config,
        IWebSocketServer webSocketServer,
        ILogger<StartWebSocketServerUseCase> logger)
    {
        _webSocketServer = webSocketServer;
        _logger = logger;

        // Fake data path
        _fakeDataPath = config["FakeDataPath"]!;

        // Tiempo entre publicaciones de mensajes
        double.TryParse(config["TimeBetweenPublishesInSeconds"]!, out _timeBetweenPublishesInSeconds);

        // Puerto del servidor WebSocket
        int.TryParse(config["WebSocketConfig:Port"]!, out _webSocketPort);
    }

    public async Task ExecuteAsync()
    {
        try
        {
            if (_isServerOnline) return;

            _isServerOnline = true;

            _ = Task.Run(
                () => _webSocketServer.StartWebSocketServerAsync(_webSocketPort),
                _cancellationTokenSource.Token);

            _ = Task.Run(() => SampleRateAsync(CancellationToken.None));

            // Leer archivos de la ruta específica
            var directories = Directory.GetDirectories(_fakeDataPath, "*", SearchOption.AllDirectories);

            // Agregamos archivos del directorio raíz
            var allFiles = Directory.GetFiles(_fakeDataPath, "*", SearchOption.AllDirectories).ToList();

            // Agregar archivos de las subcarpetas
            foreach (var directory in directories)
                allFiles.AddRange(Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly));

            if (allFiles.Count == 0)
            {
                _logger.LogWarning("No files found in the specified path");
                return;
            }

            var processedFiles = 0;

            // Procesamos cada archivo
            foreach (var file in allFiles)
            {
                ++processedFiles;

                _logger.LogInformation("Processing file: {FileName}", file);

                // Abrimos el archivo en memoria
                using (var reader = new StreamReader(file))
                {
                    string? line;
                    while ((line = await reader.ReadLineAsync(_cancellationTokenSource.Token)) != null)
                    {
                        if (line.Contains("[INFO ]")) continue;
                        // Filtramos el contenido del archivo para no enviar datos innecesarios (temporal)
                        // if (!Regex.IsMatch(line, logPattern))
                        // Publicamos el mensaje
                        await _webSocketServer.PublishMessageAsync(line, _cancellationTokenSource.Token);

                        // _logger.LogInformation(
                        //     "Message published | Current line {CurrentLine} | Waiting {SecondsToWait}...",

                        // Esperamos
                        await Task.Delay(TimeSpan.FromSeconds(_timeBetweenPublishesInSeconds),
                            _cancellationTokenSource.Token);

                        Interlocked.Increment(ref _processedThisSecond);
                    }
                }

                _logger.LogInformation("Processed {ProcessedFiles}/{FileCount} file/s", processedFiles, allFiles.Count);
            }

            _logger.LogInformation("Finished processing files");
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogError(ex, "Operation cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in InitMieSimulatorUseCase");
        }
        finally
        {
            _isServerOnline = false;
            _webSocketServer.StopServer();
            _cancellationTokenSource.Dispose();
        }
    }

    private async Task SampleRateAsync(CancellationToken ct)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(0.1));
        while (await timer.WaitForNextTickAsync(ct))
        {
            // Lee y resetea atómicamente
            var count = Interlocked.Exchange(ref _processedThisSecond, 0);
            // count == mensajes procesados en el último segundo
            _logger.LogInformation("Processed rate: {Rate} msg/s", count);
            // Aquí además puedes exportar a una variable compartida o a un gauge de métricas.
        }
    }
}
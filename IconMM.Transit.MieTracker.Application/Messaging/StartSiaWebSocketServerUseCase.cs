using System.Text.RegularExpressions;
using IconMM.Transit.MieTracker.Domain.Application.Messaging;
using IconMM.Transit.MieTracker.Domain.Messaging.WebSocket;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Messaging;

public class StartSiaWebSocketServerUseCase : IStartSiaWebSocketServerUseCase
{
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly string _fakeDataPath;
    private readonly ILogger<StartSiaWebSocketServerUseCase> _logger;
    private readonly ISiaWebSocketServer _siaWebSocketServer;
    private readonly double _timeBetweenPublishesInSeconds;
    private readonly int _webSocketPort;
    private bool _isServerOnline;

    public StartSiaWebSocketServerUseCase(
        IConfiguration config,
        ISiaWebSocketServer webSocketServer,
        ILogger<StartSiaWebSocketServerUseCase> logger)
    {
        _siaWebSocketServer = webSocketServer;
        _logger = logger;

        _fakeDataPath = config["FakeDataPath"]
                        ?? Environment.GetEnvironmentVariable("FAKE_DATA_PATH")
                        ??
                        "C:\\\\Users\\\\jmbeltran\\\\OneDrive - ICON MULTIMEDIA SL\\\\Escritorio\\\\Linea 3\\\\Pruebas";

        double.TryParse(
            config["TimeBetweenPublishesInSeconds"]
            ?? Environment.GetEnvironmentVariable("TIME_BETWEEN_PUBLISHES_IN_SECONDS")
            ?? "1",
            out _timeBetweenPublishesInSeconds);

        int.TryParse(
            config["WebSocketConfig:Port"]
            ?? Environment.GetEnvironmentVariable("WEBSOCKET_CONFIG_PORT")
            ?? "4047",
            out _webSocketPort);
    }

    public async Task ExecuteAsync()
    {
        try
        {
            if (_isServerOnline) return;
            _isServerOnline = true;

            _ = Task.Run(
                () => _siaWebSocketServer.StartSiaWebSocketServerAsync(_webSocketPort),
                _cancellationTokenSource.Token);

            var directories = Directory.GetDirectories(_fakeDataPath, "*", SearchOption.AllDirectories);
            var allFiles = Directory.GetFiles(_fakeDataPath, "*", SearchOption.AllDirectories).ToList();
            foreach (var directory in directories)
                allFiles.AddRange(Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly));

            if (allFiles.Count == 0)
            {
                _logger.LogWarning("No files found in the specified path");
                return;
            }

            var processedFiles = 0;
            var logPattern = @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} \[\w+ \]:";

            foreach (var file in allFiles)
            {
                ++processedFiles;
                _logger.LogInformation("Processing file: {FileName}", file);

                using var reader = new StreamReader(file);
                string? line;
                var lineCount = 0;

                while ((line = await reader.ReadLineAsync(_cancellationTokenSource.Token)) != null)
                {
                    ++lineCount;

                    if (!Regex.IsMatch(line, logPattern))
                    {
                        var currentDate = DateTime.Now.ToString("yyyyMMddHHmmss");
                        line = Regex.Replace(line.Trim(), @"<Hora>(\d{14})</Hora>", $"<Hora>{currentDate}</Hora>");
                    }

                    await _siaWebSocketServer.PublishMessageAsync(line, _cancellationTokenSource.Token);

                    _logger.LogInformation(
                        "Message published | Current line {CurrentLine} | Waiting {SecondsToWait}...",
                        lineCount, _timeBetweenPublishesInSeconds);

                    await Task.Delay(TimeSpan.FromSeconds(_timeBetweenPublishesInSeconds),
                        _cancellationTokenSource.Token);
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
            _logger.LogError(ex, "Error in StartSiaWebSocketServerUseCase");
        }
        finally
        {
            _isServerOnline = false;
            _siaWebSocketServer.StopServer();
            _cancellationTokenSource.Dispose();
        }
    }
}
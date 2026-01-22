// using IconMM.Transit.MieTracker.Domain.Application.Messaging;
// using IconMM.Transit.MieTracker.Domain.Messaging.Tcp;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Extensions.Logging;
//
// namespace IconMM.Transit.MieTracker.Application.Messaging;
//
// public class StartSiaTcpServerUseCase : IStartSiaTcpServerUseCase
// {
//     private readonly ISiaTcpServer _siaTcpServer;
//     private readonly ILogger<StartSiaTcpServerUseCase> _logger;
//     private readonly CancellationTokenSource _cancellationTokenSource = new();
//     private readonly string _fakeDataPath;
//     private readonly double _timeBetweenPublishesInSeconds;
//     private readonly int _webSocketPort;
//     private bool _isServerOnline;
//
//     public StartSiaTcpServerUseCase(ISiaTcpServer siaTcpServer,
//         ILogger<StartSiaTcpServerUseCase> logger,
//         IConfiguration config)
//     {
//         _siaTcpServer = siaTcpServer;
//         _logger = logger;
//
//         _fakeDataPath = config["FakeDataPath"]!;
//
//         double.TryParse(config["TimeBetweenPublishesInSeconds"], out _timeBetweenPublishesInSeconds);
//
//         int.TryParse(config["WebSocketConfig:Port"], out _webSocketPort);
//     }
//
//     public async Task ExecuteAsync()
//     {
//         try
//         {
//             if (_isServerOnline) return;
//             _isServerOnline = true;
//
//             _ = Task.Run(
//                 () => _siaTcpServer.StartSiaTcpServerAsync(_webSocketPort),
//                 _cancellationTokenSource.Token);
//
//             var directories = Directory.GetDirectories(_fakeDataPath, "*", SearchOption.AllDirectories);
//             var allFiles = Directory.GetFiles(_fakeDataPath, "*", SearchOption.AllDirectories).ToList();
//             foreach (var directory in directories)
//                 allFiles.AddRange(Directory.GetFiles(directory, "*.*", SearchOption.TopDirectoryOnly));
//             
//             if (allFiles.Count == 0)
//             {
//                 _logger.LogWarning("No files found in the specified path");
//                 return;
//             }
//             
//             var processedFiles = 0;
//             var logPattern = @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} \[\w+ \]:";
//             
//             foreach (var file in allFiles)
//             {
//                 ++processedFiles;
//                 _logger.LogInformation("Processing file: {FileName}", file);
//             
//                 using var reader = new StreamReader(file);
//                 string? line;
//                 var lineCount = 0;
//             
//                 while ((line = await reader.ReadLineAsync(_cancellationTokenSource.Token)) != null)
//                 {
//                     ++lineCount;
//             
//                     await _siaTcpServer.PublishMessageAsync(line, _cancellationTokenSource.Token);
//             
//                     _logger.LogInformation(
//                         "Message published | Current line {CurrentLine} | Waiting {SecondsToWait}...",
//                         lineCount, _timeBetweenPublishesInSeconds);
//             
//                     await Task.Delay(TimeSpan.FromSeconds(_timeBetweenPublishesInSeconds), _cancellationTokenSource.Token);
//                 }
//             
//                 _logger.LogInformation("Processed {ProcessedFiles}/{FileCount} file/s", processedFiles, allFiles.Count);
//             }
//
//             _logger.LogInformation("Finished processing files");
//         }
//         catch (OperationCanceledException ex)
//         {
//             _logger.LogError(ex, "Operation cancelled");
//         }
//         catch (Exception ex)
//         {
//             _logger.LogError(ex, "Error in StartSiaWebSocketServerUseCase");
//         }
//         finally
//         {
//             _isServerOnline = false;
//             _cancellationTokenSource.Dispose();
//         }
//     }
// }


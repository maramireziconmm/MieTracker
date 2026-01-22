using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace IconMM.Transit.MieTracker.Application.ClientEventLogic;

public class ClientEventLogicHandler : IClientEventLogicHandler
{
    private readonly ILogger _auditLogger;
    private readonly IClientEventLogicResolver _clientEventLogicResolver;
    private readonly IDeleteProcessedFramesUseCase _deleteProcessedFramesUseCase;
    private readonly IErrorFrameRepository _errorFrameRepository;
    private readonly IGetMieByIdUseCase _getMieByIdUseCase;
    private readonly ILogger<ClientEventLogicHandler> _logger;

    public ClientEventLogicHandler(
        IClientEventLogicResolver clientEventLogicResolver,
        IGetMieByIdUseCase getMieByIdUseCase,
        IDeleteProcessedFramesUseCase deleteProcessedFramesUseCase,
        ILogger<ClientEventLogicHandler> logger,
        ILoggerFactory loggerFactory, IErrorFrameRepository errorFrameRepository)
    {
        _clientEventLogicResolver = clientEventLogicResolver;
        _getMieByIdUseCase = getMieByIdUseCase;
        _deleteProcessedFramesUseCase = deleteProcessedFramesUseCase;
        _logger = logger;
        _errorFrameRepository = errorFrameRepository;
        _auditLogger = loggerFactory.CreateLogger("Audit");
    }

    public async Task ExecuteAsync(FrameEntity entity)
    {
        try
        {
            if (!_clientEventLogicResolver.TryResolve(entity.ClientName, out var clientEventLogic))
            {
                _logger.LogWarning("Client event logic not found for {ClientName}", entity.ClientName);
                return;
            }

            _auditLogger.LogInformation("[DOMAIN_FRAME] {Frame}", JsonSerializer.Serialize(entity));

            var mieEntity = await _getMieByIdUseCase.ExecuteAsync(entity.MieId);
            if (mieEntity is null)
            {
                _logger.LogWarning("MIE not found for {MieId} ", entity.MieId);
                return;
            }

            await clientEventLogic!.ExecuteAsync(entity, mieEntity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while executing client event logic");
            await _errorFrameRepository.AddAsync(new ErrorFrameEntity
            {
                Error = $"Message: {ex.Message} | StackTrace: {ex.StackTrace}",
                Frame = JsonConvert.SerializeObject(entity)
            });
        }
        finally
        {
            await _deleteProcessedFramesUseCase.ExecuteAsync(entity);
        }
    }
}
using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CheckTrainGarageLockInUseCase : ICheckTrainGarageLockInUseCase
{
    private readonly IGetGarageLockInByTecnicalKeyDirUseCase _getGarageLockInByTecnicalKeyDirUseCase;
    private readonly ILogger<CheckTrainGarageLockInUseCase> _logger;

    public CheckTrainGarageLockInUseCase(IGetGarageLockInByTecnicalKeyDirUseCase getGarageLockInByTecnicalKeyDirUseCase,
        ILogger<CheckTrainGarageLockInUseCase> logger)
    {
        _getGarageLockInByTecnicalKeyDirUseCase = getGarageLockInByTecnicalKeyDirUseCase;
        _logger = logger;
    }

    public async Task<GarageLockInEntity?> ExecuteAsync(TrainEntity train)
    {
        if (!train.IsScheduleForStabling) return null;
        _logger.LogInformation("Train {TrainId} is schedule for stabling",
            train.TechnicalKey);
        var garageLockIn =
            await _getGarageLockInByTecnicalKeyDirUseCase.ExecuteAsync(train.TechnicalKey, train.Direction);
        return garageLockIn;
    }
}
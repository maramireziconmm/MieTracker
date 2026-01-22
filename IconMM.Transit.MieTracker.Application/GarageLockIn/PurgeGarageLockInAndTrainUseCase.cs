using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.GarageLockIn;

public class PurgeGarageLockInAndTrainUseCase : IPurgeGarageLockInAndTrainUseCase
{
    private readonly IDeleteGarageLockInByTechnicalKeyDirUseCase _deleteGarageLockInByTechnicalKeyDirUseCase;
    private readonly IDeleteMultipleTrainUseCase _deleteMultipleTrainUseCase;
    private readonly ILogger<PurgeGarageLockInAndTrainUseCase> _logger;

    public PurgeGarageLockInAndTrainUseCase(ILogger<PurgeGarageLockInAndTrainUseCase> logger,
        IDeleteMultipleTrainUseCase deleteMultipleTrainUseCase,
        IDeleteGarageLockInByTechnicalKeyDirUseCase deleteGarageLockInByTechnicalKeyDirUseCase)
    {
        _logger = logger;
        _deleteMultipleTrainUseCase = deleteMultipleTrainUseCase;
        _deleteGarageLockInByTechnicalKeyDirUseCase = deleteGarageLockInByTechnicalKeyDirUseCase;
    }

    public async Task ExecuteAsync(GarageLockInEntity garageLockIn, TrainEntity train, string trackDenomination)
    {
        _logger.LogInformation("Train {TrainId} in Cv {Cv} with garage lock in {GarageLockIn} matched", 
            train.TechnicalKey, trackDenomination, garageLockIn.GarageDenomination);

        await _deleteMultipleTrainUseCase.ExecuteAsync([train]);
        _logger.LogInformation("Train {TrackTechnicalKey} deleted", train.TechnicalKey);

        if (await _deleteGarageLockInByTechnicalKeyDirUseCase.ExecuteAsync(garageLockIn.TechnicalKey,
                (int)garageLockIn.Direction))
            _logger.LogInformation(
                "Garage lock in for Train {TrackTechnicalKey} with direction {Direction} " +
                "deleted", train.TechnicalKey, train.Direction);
    }
}
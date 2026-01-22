using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CheckIfTrainExistsUseCase : ICheckIfTrainExistsUseCase
{
    private readonly IGetJourneyByLineNemonicUseCase _getJourneyByLineNemonicUseCase;


    private readonly IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;

    private readonly ILogger<CheckIfTrainExistsUseCase> _logger;

    public CheckIfTrainExistsUseCase(IGetJourneyByLineNemonicUseCase getJourneyByLineNemonicUseCase,
        ILogger<CheckIfTrainExistsUseCase> logger,
        IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase)
    {
        _getJourneyByLineNemonicUseCase = getJourneyByLineNemonicUseCase;
        _logger = logger;
        _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase = getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase;
    }

    public async Task<TrainEntity?> ExecuteAsync( /*OlCvEntity message*/ string line, Direction direction,
        string trainName)
    {
        //TODO: ver como se comporta el sistema con varias líneas ya que hay problemas de como se han dado de alta, ejemplo línea 7
        // Si una línea tiene 2 partes tal vez se debería de identificar como 7A y 7B y así en el sistema tenemos todo único.
        // Actualmente el problema más grande que hay es que varios trayectos (Journey) pueden tener el mismo identificador de línea

        // Get Journey to compare with line_nemonic
        var journeyEntity = (await _getJourneyByLineNemonicUseCase.ExecuteAsync(line, direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        }))?.Find(x => x.JourneyTypeId == direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        });

        if (journeyEntity == null)
        {
            _logger.LogWarning("Journey with line_nemonic {LineNemonic} not found",
                line);
            return null;
        }

        // Get all TrainRoute by technicalKey and dir

        var trainEntity =
            await _getTrainByTechnicalKeyDirAndExternalJourneyIdUseCase.ExecuteAsync(trainName, direction,
                journeyEntity.ExternalId);

        if (trainEntity is not null) return trainEntity;
        _logger.LogWarning(
            "Train with technicalKey {TechnicalKey} and direction {Direction} not found",
            trainName, direction.ToString());
        return null;
    }
}
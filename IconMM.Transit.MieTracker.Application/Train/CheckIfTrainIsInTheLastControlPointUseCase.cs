using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CheckIfTrainIsInTheLastControlPointUseCase : ICheckIfTrainIsInTheLastControlPointUseCase
{
    private readonly IGetControlPointByExternalIdUseCase _getControlPointByExternalIdUseCase;


    private readonly IGetJourneyByLineNemonicUseCase _getJourneyByLineNemonicUseCase;
    private readonly IGetRouteByExternalJourneIdDirUseCase _getRouteByExternalJourneIdDirUseCase;
    private readonly ILogger<CheckIfTrainIsInTheLastControlPointUseCase> _logger;

    public CheckIfTrainIsInTheLastControlPointUseCase(ILogger<CheckIfTrainIsInTheLastControlPointUseCase> logger,
        IGetControlPointByExternalIdUseCase getControlPointByExternalIdUseCase,
        IGetJourneyByLineNemonicUseCase getJourneyByLineNemonicUseCase,
        IGetRouteByExternalJourneIdDirUseCase getRouteByExternalJourneIdDirUseCase)

    {
        _logger = logger;
        _getControlPointByExternalIdUseCase = getControlPointByExternalIdUseCase;
        _getJourneyByLineNemonicUseCase = getJourneyByLineNemonicUseCase;
        _getRouteByExternalJourneIdDirUseCase = getRouteByExternalJourneIdDirUseCase;
    }

    public async Task<bool> ExecuteAsync(TrackEntity track, string lineNemonic)
    {
        // Find ControlPointEntity by externalId
        var controlPoint = await _getControlPointByExternalIdUseCase.ExecuteAsync(track.ExternalControlPointId);

        if (controlPoint == null)
        {
            _logger.LogWarning(
                "ExternalTrackId {ExternalTrackId} linked to {ControlPointExternalId} not found",
                track.ExternalId, track.ExternalControlPointId);
            return false;
        }

        //TODO: ver como se comporta el sistema con varias líneas ya que hay problemas de como se han dado de alta, ejemplo línea 7
        // Si una línea tiene 2 partes tal vez se debería de identificar como 7A y 7B y así en el sistema tenemos todo único.
        // Actualmente el problema más grande que hay es que varios trayectos (Journey) pueden tener el mismo identificador de línea

        // Get Journey to compare with line_nemonic
        var journeyEntity = (await _getJourneyByLineNemonicUseCase.ExecuteAsync(lineNemonic, track.Direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        }))?.Find(x => x.JourneyTypeId == track.Direction switch
        {
            Direction.Right => JourneyType.Outbound,
            _ => JourneyType.Inbound
        });

        _logger.LogDebug("Journey with line_nemonic {LineNemonic} found", lineNemonic);

        if (journeyEntity == null)
        {
            _logger.LogWarning("Journey with line_nemonic {LineNemonic} not found",
                lineNemonic);
            return false;
        }

        var routes =
            await _getRouteByExternalJourneIdDirUseCase.ExecuteAsync(journeyEntity.ExternalId, track.Direction);
        _logger.LogDebug("Routes with externalJourneyId {JourneyExternalId} and direction " +
                         "{Direction} found", journeyEntity.ExternalId, track.Direction);

        // Find controlPoint index by externalControlPointId
        var index = routes.FindIndex(x => x.ExternalControlPointId == controlPoint.ExternalId);
        _logger.LogDebug("ControlpointId {ControlPointExternalId} is {Result}",
            controlPoint.ExternalId, routes.Count - 1 == index ? "last stop" : "NOT last stop");

        // If index of train route is the lastest return true
        return routes.Count - 1 == index;
    }
}
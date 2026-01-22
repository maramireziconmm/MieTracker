using System.Collections.Concurrent;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class ManageDynamicTrainDelayUseCase : IManageDynamicTrainDelayUseCase
{
    // Diccionario para los trenes activos
    private readonly ConcurrentDictionary<string, string> _activeKeyByTrainDir = new();

    private readonly ConcurrentDictionary<(
        TrainEntity TrainEntity,
        TrackEntity TrackEntity,
        string LineNemonic,
        Direction Direction),
        (DateTime StartUtc, CancellationTokenSource Token)> _dic = new();

    private readonly IGetJourneyByExternalIdUseCase _getJourneyByExternalIdUseCase;

    private readonly ILogger<ManageDynamicTrainDelayUseCase> _logger;

    // Diccionario para los retrasos dinámicos
    private readonly ConcurrentDictionary<string, (
        DateTime StartUtc,
        CancellationTokenSource Token
        )> _trainTokens = new();

    public ManageDynamicTrainDelayUseCase(
        ILogger<ManageDynamicTrainDelayUseCase> logger,
        IGetJourneyByExternalIdUseCase getJourneyByExternalIdUseCase)
    {
        _logger = logger;
        _getJourneyByExternalIdUseCase = getJourneyByExternalIdUseCase;
    }

    public async Task ExecuteAsync(TrainEntryEventEntity trainEntryEvent)
    {
        // Obtiene la ruta del viaje 
        var journey = await _getJourneyByExternalIdUseCase.ExecuteAsync(
            trainEntryEvent.Train.ExternalJourneyId);

        if (journey == null) return;

        // Obtiene la clave del tren 
        var technicalKey = trainEntryEvent.Train.TechnicalKey.Trim().ToUpperInvariant();
        var dir = trainEntryEvent.Train.Direction;
        var cv = trainEntryEvent.Track.Denomination.Trim().ToUpperInvariant();
        var line = journey.LineNemonic;

        // Clave para los trenes con CV
        var key = $"{technicalKey}|{dir}|{line}|{cv}";

        // Clave para los trenes activos
        var trainDirKey = $"{technicalKey}|{dir}|{line}";

        // Si viene con otra CV diferente, corta su monitor y empieza otro nuevo
        if (_activeKeyByTrainDir.TryGetValue(trainDirKey, out var prevKey) && prevKey != key)
            // Intentar eliminar el registro y cancelar el token del CV 
            if (_trainTokens.TryRemove(prevKey, out var prev))
            {
                try
                {
                    await prev.Token.CancelAsync();
                    prev.Token.Dispose();
                }
                catch
                {
                    /* ignore */
                }

                _logger.LogInformation("CV change for train {Train}: {PrevKey} -> {NewKey}",
                    trainEntryEvent.Train.TechnicalKey, prevKey, key);

                _logger.LogInformation("Tiempo en este cv {Secs}",
                    Secs(DateTime.UtcNow - prev.StartUtc));
            }

        // Assignar al tren activo la key (la misma que el tren pro con el CV)
        _activeKeyByTrainDir[trainDirKey] = key;

        var defined = trainEntryEvent.Track.DefinedDuration;
        var margin = trainEntryEvent.Track.SecurityTime;

        var startUtc = DateTime.UtcNow;

        var cts = new CancellationTokenSource();

        var created = false;

        // Agregar o actualizar el token del tren (si no existe se agrega y si no se actualiza)
        _trainTokens.AddOrUpdate(
            key,
            _ =>
            {
                created = true;
                return (startUtc, cts);
            },
            (_, old) =>
            {
                try
                {
                    old.Token.Cancel();
                }
                catch
                {
                    _logger.LogWarning("Error canceling token for train {Train}",
                        trainEntryEvent.Train.TechnicalKey);
                }

                old.Token.Dispose();
                return (DateTime.UtcNow, cts);
            });

        _logger.LogInformation("Train {Arrived} arrived to {Track}, timer {Action} for {Key}",
            trainEntryEvent.Train.TechnicalKey, trainEntryEvent.Track.Denomination,
            created ? "STARTED" : "RESTARTED", key);

        try
        {
            // 
            var firstBeat = true;

            while (_trainTokens.TryGetValue(key, out var entry) && ReferenceEquals(entry.Token, cts))
            {
                if (firstBeat)
                {
                    await Task.Delay(defined * 1000, cts.Token);
                    firstBeat = false;
                }
                else
                {
                    await Task.Delay(margin * 1000, cts.Token);
                }

                var now = DateTime.UtcNow;
                var elapsed = Secs(now - entry.StartUtc);
                var delay = elapsed - defined;

                if (delay > margin)
                {
                    _logger.LogInformation(
                        "+ {Secs}S de retraso en el tren {Train} en el cv {Track} afecta a la estación " +
                        "{ControlPoint}",
                        margin,
                        trainEntryEvent.Train.TechnicalKey,
                        trainEntryEvent.Track.Denomination,
                        trainEntryEvent.Track.ExternalControlPointId);
                    // TODO: Notificar retraso

                    _logger.LogInformation("Retraso {Delay}s para {Train} en {Track}",
                        delay, trainEntryEvent.Train.TechnicalKey, trainEntryEvent.Track.Denomination);

                    //se ha hablado de que el retraso se notifique cuando sea algo significativo, es decir por ejemplo cada minuto o algo asi
                }
            }
        }
        catch (TaskCanceledException)
        {
            _logger.LogInformation("Salida de CV {Track}",
                trainEntryEvent.Track.Denomination);
        }
        finally
        {
            if (_trainTokens.TryGetValue(key, out var current) && ReferenceEquals(current.Token, cts))
                _trainTokens.TryRemove(key, out _);

            cts.Dispose();
        }
    }

    private static int Secs(TimeSpan ts)
    {
        return (int)ts.TotalSeconds;
    }
}
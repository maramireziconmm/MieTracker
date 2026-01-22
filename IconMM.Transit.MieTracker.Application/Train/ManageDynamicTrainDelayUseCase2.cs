using System.Collections.Concurrent;
using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class ManageDynamicTrainDelayUseCase2 : IManageDynamicTrainDelayUseCase
{
    //TODO: Revisar el funcionamiento de cuando va retrasado el tren y se cancela manualmente que no entra en el switch
    private readonly ConcurrentDictionary<(
        string TrainKey,
        string LineNemonic,
        Direction Direction),
        (DateTime StartUtc, TrackEntity TrackEntity, CancellationTokenSource Token)> _dic = new();

    private readonly IGetJourneyByExternalIdUseCase _getJourneyByExternalIdUseCase;

    private readonly ILogger<IManageDynamicTrainDelayUseCase> _logger;

    public ManageDynamicTrainDelayUseCase2(
        ILogger<IManageDynamicTrainDelayUseCase> logger,
        IGetJourneyByExternalIdUseCase getJourneyByExternalIdUseCase)
    {
        _logger = logger;
        _getJourneyByExternalIdUseCase = getJourneyByExternalIdUseCase;
    }

    public async Task ExecuteAsync(TrainEntryEventEntity trainEntryEvent)
    {
        // 1) Journey
        var journey = await _getJourneyByExternalIdUseCase.ExecuteAsync(
            trainEntryEvent.Train.ExternalJourneyId);
        if (journey == null)
        {
            _logger.LogWarning(
                "No se ha encontrado Journey para el tren {TrainId} (ExternalJourneyId={ExtJourneyId}).",
                trainEntryEvent.Train.TechnicalKey, trainEntryEvent.Train.ExternalJourneyId);
            return;
        }

        // 2) Clave
        var train = trainEntryEvent.Train;
        var dir = train.Direction;
        var line = journey.LineNemonic;
        var key = (TrainKey: train.TechnicalKey, LineNemonic: line, Direction: dir);
        var defined = TimeSpan.FromSeconds(trainEntryEvent.Track.DefinedDuration);
        var security = TimeSpan.FromSeconds(trainEntryEvent.Track.SecurityTime);
        var lastEntry = DateTime.UtcNow;
        var cvNew = trainEntryEvent.Track.Denomination.Trim().ToUpperInvariant();

        // 3) ¿Existe?
        if (_dic.TryGetValue(key, out var current))
        {
            var cvOld = current.TrackEntity.Denomination.Trim().ToUpperInvariant();

            // MISMO CV
            if (cvOld == cvNew)
            {
                if (!current.Token.IsCancellationRequested)
                {
                    // Refresh SÓLO si el token sigue vivo
                    // (elige si quieres conservar StartUtc para medir desde la 1ª entrada)
                    _dic[key] = (current.StartUtc /* o DateTime.UtcNow */, trainEntryEvent.Track, current.Token);

                    _logger.LogInformation(
                        "El tren {TrainId} sigue en {CV} (línea {Line}, dir {Dir}). Refrescado.",
                        train.TechnicalKey, cvNew, line, dir);
                    return;
                }

                // El token está muerto ⇒ crear nuevo y re-iniciar monitor
                var revivedCts = new CancellationTokenSource();
                _dic[key] = (DateTime.UtcNow, trainEntryEvent.Track, revivedCts);

                _logger.LogInformation("Re-iniciado monitor (mismo CV) para tren {TrainId} en {CV}.",
                    train.TechnicalKey, cvNew);

                _ = MonitorTerminationAsync(key, revivedCts, lastEntry, defined, security);
                return;
            }

            // DISTINTO CV → nuevo CTS + monitor
            var newCts = new CancellationTokenSource();
            _dic[key] = (DateTime.UtcNow, trainEntryEvent.Track, newCts);

            // Luego cancelas/limpias el anterior
            try
            {
                current.Token.Cancel();
            }
            catch
            {
                /* noop */
            }

            try
            {
                current.Token.Dispose();
            }
            catch
            {
                /* noop */
            }

            _ = MonitorTerminationAsync(key, newCts, lastEntry, defined, security);
            return;
        }

        // 4) No existía → crear CTS + guardar + monitor
        var ctsNew = new CancellationTokenSource();
        _dic[key] = (DateTime.UtcNow, trainEntryEvent.Track, ctsNew);

        _logger.LogInformation("Tren {TrainId} entra en {CV}.",
            train.TechnicalKey, cvNew);

        _ = MonitorTerminationAsync(key, ctsNew, lastEntry, defined, security);
    }

    private static int Secs(TimeSpan ts)
    {
        return (int)ts.TotalSeconds;
    }

    /// <summary>
    ///     Supervisa el ciclo de vida de la entrada y determina el motivo de terminación:
    ///     - Timeout (automática): gana Task.Delay(timeout) → OnTimeoutCancel y se propaga Cancel().
    ///     - Manual: gana Task.Delay(infinite, cts.Token) → OnManualCancel.
    /// </summary>
    private async Task MonitorTerminationAsync(
        (string TrainKey, string LineNemonic, Direction Direction) key,
        CancellationTokenSource cts,
        DateTime LastEntry,
        TimeSpan defined,
        TimeSpan security)
    {
        var timeoutTask = Task.Delay(defined + security); // automática
        var manualTask = Task.Delay(Timeout.InfiniteTimeSpan, cts.Token); // manual

        Task winner;
        try
        {
            winner = await Task.WhenAny(timeoutTask, manualTask).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error interno del monitor para tren {TrainId}",
                key.TrainKey);
            return;
        }

        if (winner == timeoutTask)
        {
            // Evita actuar sobre tokens antiguos si ya se reemplazó la entrada:
            if (!_dic.TryGetValue(key, out var current) || !ReferenceEquals(current.Token, cts))
                return;
            // AUTOMÁTICA (timeout) → marcar retraso y rearmar periodo security repetible
            try
            {
                _logger.LogInformation("Retraso del {TrainId} en {CV} de {Secs} segundos",
                    key.TrainKey, current.TrackEntity.Denomination, (int)security.TotalSeconds);

                // 1) Cancelar/limpiar el CTS actual
                try
                {
                    cts.Cancel();
                }
                catch
                {
                    /* noop */
                }

                try
                {
                    cts.Dispose();
                }
                catch
                {
                    /* noop */
                }

                IniciarTickSecurity(key, defined, security); // ← esto rearma ticks cada 'security'
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar timeout del tren {TrainId}.",
                    key.TrainKey);
            }
        }

        else
        {
            // MANUAL: no dependas de ReferenceEquals; puede que ya se haya reemplazado el token en _dic
            //     try
            //     {
            //         _dic.TryGetValue(key, out var curM);
            //         var cv = curM.TrackEntity?.Denomination ?? "(desconocido)";
            //
            //         _logger.LogInformation("[{ClassName}] Cancelación MANUAL para {TrainId} en {CV}.",
            //             _className, key.TrainKey, cv);
            //     }
            //     catch (Exception ex)
            //     {
            //         _logger.LogError(ex, "[{ClassName}] Error al procesar cancelación manual del tren {TrainId}.",
            //             _className, key.TrainKey);
            //     }
            //     finally
            //     {
            //         try
            //         {
            //             cts.Dispose();
            //         }
            //         catch
            //         {
            //         }
            //     }
            //
            //     return;

            try
            {
                _dic.TryGetValue(key, out var curM);

                var now = DateTime.UtcNow;
                var elapsed = now - LastEntry;

                switch (elapsed)
                {
                    // ADELANTO → elapsed < defined
                    case var time when time < defined:
                        var adelantado = (defined - elapsed).TotalSeconds;
                        _logger.LogInformation(
                            "Adelanto de {Secs}s tren {Train} en el {CV}",
                            (int)adelantado,
                            key.TrainKey,
                            curM.TrackEntity.Denomination
                        );
                        break;

                    // NORMAL → entre defined y defined+security
                    case var time when time <= defined + security:
                        _logger.LogInformation(
                            "Tren {Train} dentro del margen en {CV}",
                            key.TrainKey,
                            curM.TrackEntity.Denomination
                        );
                        break;

                    // RETRASO → elapsed > defined+security
                    default:
                        var retraso = (elapsed - defined).TotalSeconds;
                        _logger.LogInformation(
                            "Retraso de {Secs}s tren {Train} en el {CV}",
                            (int)retraso,
                            key.TrainKey,
                            curM.TrackEntity.Denomination
                        );
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al procesar cancelación manual del tren {TrainId}.",
                    key.TrainKey
                );
            }
            finally
            {
                try
                {
                    cts.Dispose();
                }
                catch
                {
                    _logger.LogError("Error al disposear el CTS");
                }
            }
        }
    }

    private void IniciarTickSecurity(
        (string TrainKey, string LineNemonic, Direction Direction) key,
        TimeSpan defined,
        TimeSpan security)
    {
        if (!_dic.TryGetValue(key, out var snapshot))
            return;

        var tickCts = new CancellationTokenSource();

        var newValue = (snapshot.StartUtc, snapshot.TrackEntity, tickCts);

        if (!_dic.TryUpdate(key, newValue, snapshot))
        {
            tickCts.Dispose();
            return;
        }

        tickCts.CancelAfter(security);

        _ = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, tickCts.Token);
            }
            catch (TaskCanceledException)
            {
                if (!_dic.TryGetValue(key, out var cur) || !ReferenceEquals(cur.Token, tickCts))
                {
                    tickCts.Dispose();
                    return;
                }

                // Aquí ha vencido el periodo de security → retraso
                var overrun = DateTime.UtcNow - cur.StartUtc - defined;
                _logger.LogInformation(
                    "Retraso de {Secs} segundos para el tren {Train} en el {CV} con un total de {SescsTotal}",
                    Secs(security),
                    key.TrainKey,
                    cur.TrackEntity.Denomination,
                    Math.Max(0, (int)Math.Round(overrun.TotalSeconds))
                );

                // TODO: enviar evento de retraso

                tickCts.Dispose();

                // Rearmamos el siguiente tick de forma recursiva
                IniciarTickSecurity(key, defined, security);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en tick de security del tren {TrainId}.",
                    key.TrainKey);
                tickCts.Dispose();
            }
        });
    }
}
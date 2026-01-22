using System.Runtime.InteropServices;
using IconMM.Transit.MieTracker.Domain.Application.ClientEventLogic;
using IconMM.Transit.MieTracker.Domain.Application.Frame;
using IconMM.Transit.MieTracker.Domain.Application.Init;
using IconMM.Transit.MieTracker.Domain.ChangeStream;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;

namespace IconMM.Transit.MieTracker.Application.Init;

/// <summary>
///     Inicializa la suscripción al stream de frames y arranca el procesamiento de eventos.
///     Se encarga de registrar el handler de eventos del cliente y de lanzar el ChangeStream
///     que procesará las colecciones de frames procesados.
/// </summary>
public class InitEventTriggerUseCase : IInitEventTriggerUseCase
{
    private readonly IFrameChangeStream _changeStream;
    private readonly IClientEventLogicHandler _clientEventLogicHandler;
    private readonly IHostEnvironment _hostedEnvironment;
    private readonly ILogger<InitEventTriggerUseCase> _logger;
    private readonly ISuscribeToFrameChangeStreamUseCase _suscribeToFrameChangeStreamUseCase;

    /// <summary>
    ///     Crea una nueva instancia de <see cref="InitEventTriggerUseCase" />.
    /// </summary>
    /// <param name="changeStream">Servicio encargado de ejecutar el ChangeStream que procesa los frames.</param>
    /// <param name="suscribeToFrameChangeStreamUseCase">Caso de uso que suscribe callbacks al stream de frames entrantes.</param>
    /// <param name="logger">Logger para registrar información y advertencias.</param>
    /// <param name="clientEventLogicHandler">Handler que procesa cada frame recibido.</param>
    /// <param name="hostedEnvironment">Información del entorno de hospedaje (Development/Production).</param>
    public InitEventTriggerUseCase(IFrameChangeStream changeStream,
        ISuscribeToFrameChangeStreamUseCase suscribeToFrameChangeStreamUseCase,
        ILogger<InitEventTriggerUseCase> logger,
        IClientEventLogicHandler clientEventLogicHandler,
        IHostEnvironment hostedEnvironment)
    {
        _changeStream = changeStream;
        _suscribeToFrameChangeStreamUseCase = suscribeToFrameChangeStreamUseCase;
        _logger = logger;
        _clientEventLogicHandler = clientEventLogicHandler;
        _hostedEnvironment = hostedEnvironment;
    }

    /// <summary>
    ///     Ejecuta la inicialización: suscribe el handler de frames y arranca el ChangeStream en segundo plano.
    /// </summary>
    /// <returns>Una tarea que representa la operación asíncrona de inicialización.</returns>
    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Starting initialization...");

        await _suscribeToFrameChangeStreamUseCase.ExecuteAsync(async (frame, _) =>
        {
            await _clientEventLogicHandler.ExecuteAsync(frame);
        });

        var collectionName =
            $"Processed_frames{(_hostedEnvironment.IsDevelopment() ? $"_{TryGetWindowsMachineGuidSuffixForDev()}" : "")}";
        _ = Task.Run(() => _changeStream.ExecuteAsync(collectionName));
    }

    /// <summary>
    ///     Devuelve los primeros 8 caracteres del MachineGuid de Windows si:
    ///     - Estamos en entorno <c>Development</c>, y
    ///     - El proceso se ejecuta en Windows, y
    ///     - Se puede leer <c>HKLM\SOFTWARE\Microsoft\Cryptography\MachineGuid</c>
    ///     En cualquier otro caso devuelve <c>null</c>.
    /// </summary>
    /// <returns>Un string con el sufijo de 8 caracteres (en mayúsculas) o <c>null</c> si no procede.</returns>
    private string? TryGetWindowsMachineGuidSuffixForDev()
    {
        try
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return null;

            var view = Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Registry32;
            using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
            using var crypto = hklm.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography", false);
            var raw = crypto?.GetValue("MachineGuid") as string;

            if (string.IsNullOrWhiteSpace(raw))
                return null;

            // normaliza y acorta a 8 caracteres para tener un sufijo compacto
            var compact = raw.Replace("-", "").Trim();
            if (compact.Length >= 8)
                compact = compact.Substring(0, 8);

            return compact.ToUpperInvariant();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Unable to read MachineGuid; skipping dev suffix.");
            return null;
        }
    }
}
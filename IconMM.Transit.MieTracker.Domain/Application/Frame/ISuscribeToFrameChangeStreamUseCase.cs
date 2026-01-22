using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

/// <summary>
///     Metodo SOLO para suscribirse al change stream
/// </summary>
/// <returns></returns>
public interface ISuscribeToFrameChangeStreamUseCase
{
    Task ExecuteAsync(Func<FrameEntity, CancellationToken, Task> onFrame,
        CancellationToken cancellationToken = default);
}
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IHandleWrapperFrameChangeStreamUseCase
{
    /// <summary>
    ///     Aqui controlamos el procesamiento de los mensajes
    /// </summary>
    /// <param name="entity"></param>
    /// <returns></returns>
    Task ExecuteAsync(FrameEntity entity);
}
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Frame;

public interface IInsertDiaryFrameUseCase
{
    /// <summary>
    ///     Método para insertar tramas diarias
    /// </summary>
    /// <param name="frame"></param>
    /// <returns></returns>
    Task ExecuteAsync(FrameEntity frame);
}
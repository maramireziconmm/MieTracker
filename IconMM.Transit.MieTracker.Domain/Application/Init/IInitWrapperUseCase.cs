namespace IconMM.Transit.MieTracker.Domain.Application.Init;

public interface IInitWrapperUseCase
{
    /// <summary>
    ///     Iniciamos el Wrapper con sus procesos
    /// </summary>
    /// <returns></returns>
    Task ExecuteAsync();
}
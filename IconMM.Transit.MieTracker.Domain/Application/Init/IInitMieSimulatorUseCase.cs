namespace IconMM.Transit.MieTracker.Domain.Application.Init;

public interface IInitMieSimulatorUseCase
{
    /// <summary>
    ///     Método para inicializar el simulador
    /// </summary>
    /// <returns></returns>
    Task ExecuteAsync();
}
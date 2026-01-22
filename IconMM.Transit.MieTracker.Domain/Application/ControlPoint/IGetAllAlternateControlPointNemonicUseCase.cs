namespace IconMM.Transit.MieTracker.Domain.Application.ControlPoint;

public interface IGetAllAlternateControlPointNemonicUseCase
{
    IAsyncEnumerable<(int ControlPointId, string[] Nemonics)> ExecuteAsync();
}
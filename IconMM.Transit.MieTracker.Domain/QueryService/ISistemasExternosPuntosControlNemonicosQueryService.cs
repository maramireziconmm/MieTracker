namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ISistemasExternosPuntosControlNemonicosQueryService
{
    IAsyncEnumerable<(int ControlPointId, string[] Nemonics)> GetAllStreamAsync(int batchSize = 50_000);
}
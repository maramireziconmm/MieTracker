namespace IconMM.Transit.MieTracker.Domain.ChangeStream;

public interface IFrameChangeStream : IChangeStreamEvent
{
    Task ExecuteAsync(string collectionName, CancellationToken cancellationToken = default);
}
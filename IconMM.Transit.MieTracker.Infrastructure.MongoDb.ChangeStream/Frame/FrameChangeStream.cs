using IconMM.Transit.MieTracker.Domain.ChangeStream;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.ChangeSteam.Frame;

/// <summary>
///     Handles MongoDB Change Streams for the Frame collection.
/// </summary>
public class FrameChangeStream : BaseQueryService, IFrameChangeStream
{
    private readonly ILogger<FrameChangeStream> _logger;

    /// <summary>
    ///     Initializes a new instance of the <see cref="FrameChangeStream" /> class.
    /// </summary>
    /// <param name="mongoDatabase">The MongoDB database instance.</param>
    /// <param name="logger">The logger instance for logging.</param>
    public FrameChangeStream(IMongoDatabase mongoDatabase, ILogger<FrameChangeStream> logger) : base(mongoDatabase)
    {
        _logger = logger;
    }

    /// <summary>
    ///     Event triggered when a change is received from the Change Stream.
    /// </summary>
    public event EventHandler<FrameEntity>? OnChangeReceived;

    /// <summary>
    ///     Executes the Change Stream listener for the specified collection.
    /// </summary>
    /// <param name="collectionName">The name of the MongoDB collection to monitor.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ExecuteAsync(string collectionName, CancellationToken cancellationToken = default)
    {
        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("Opening ChangeStream on the '{CollectionName}' collection...", collectionName);

        // Define the pipeline to filter for insert operations only
        var pipeline = new EmptyPipelineDefinition<ChangeStreamDocument<FrameDto>>()
            .Match(c => c.OperationType == ChangeStreamOperationType.Insert);

        BsonDocument? resumeToken = null;
        var delay = TimeSpan.FromSeconds(2);

        var collection = GetCollection<FrameDto>(collectionName);

        while (!cancellationToken.IsCancellationRequested)
            try
            {
                var options = new ChangeStreamOptions
                {
                    // Specifies that the full document should be included in the Change Stream response.
                    FullDocument = ChangeStreamFullDocumentOption.UpdateLookup,
                    // Limits the number of documents the server sends in a batch.
                    BatchSize = 100,
                    // Maximum time the server waits before sending results, even if the batch is not full.
                    MaxAwaitTime = TimeSpan.FromSeconds(10),
                    ResumeAfter = resumeToken
                };

                using var cursor = await collection.WatchAsync(pipeline, options, cancellationToken);
                delay = TimeSpan.FromSeconds(2);

                _logger.LogInformation(
                    "Subscribed to ChangeStream on collection '{CollectionName}'. Listening for changes...",
                    collectionName);

                while (await cursor.MoveNextAsync(cancellationToken))
                    foreach (var changeStreamDocument in cursor.Current)
                    {
                        if (changeStreamDocument.OperationType != ChangeStreamOperationType.Insert) continue;

                        if (changeStreamDocument.FullDocument is null)
                        {
                            _logger.LogWarning("FullDocument is null for Insert on '{Collection}'.",
                                collection.CollectionNamespace.CollectionName);
                            continue;
                        }

                        if (_logger.IsEnabled(LogLevel.Debug))
                            _logger.LogDebug("Detected change in MongoDB");

                        var entity = changeStreamDocument.FullDocument.ToDomain();
                        OnChangeReceived?.Invoke(this, entity);

                        resumeToken = changeStreamDocument.ResumeToken;
                    }
            }
            catch (MongoConnectionException ex) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Mongo connection offline. Retying in {Delay}. Token={Token}", delay,
                    resumeToken);
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60)); // Exponential backoff
            }
            catch (TimeoutException ex) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(ex, "Server timeout. Retrying in {Delay}.", delay);
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error not managed. Waiting {Delay} and continuing.", delay);
                await Task.Delay(delay, cancellationToken);
                delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60));
            }

        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("Cursor opened, listening for changes in MongoDB...");
    }
}
using System.Collections.Concurrent;

namespace IconMM.Transit.MieTracker.Benchmarks;

public sealed class TokenManager : IDisposable
{
    private static readonly Lazy<TokenManager> _instance = new(() => new TokenManager());
    private readonly TimeSpan _checkInterval;
    private readonly CancellationTokenSource _loopCts;
    private readonly Task? _loopTask;

    private readonly ConcurrentDictionary<string, (DateTime expireAt, Action onExpired)> _tokens;
    private bool _disposed;

    private TokenManager(TimeSpan? checkInterval = null)
    {
        _tokens = new ConcurrentDictionary<string, (DateTime, Action)>();
        _loopCts = new CancellationTokenSource();
        _checkInterval = checkInterval ?? TimeSpan.FromMilliseconds(10);
        _loopTask = Task.Run(RunExpirationLoop);
    }

    public static TokenManager Instance => _instance.Value;

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _loopCts.Cancel();
        _loopTask?.Wait();
        _loopCts.Dispose();
    }

    public void AddOrRenewToken(string key, TimeSpan duration, Action onExpired)
    {
        var expireAt = DateTime.UtcNow + duration;
        _tokens.AddOrUpdate(key,
            _ => (expireAt, onExpired),
            (_, _) => (expireAt, onExpired));
    }

    public bool CancelToken(string key)
    {
        return _tokens.TryRemove(key, out _);
    }

    public bool TryGetTokenExpiration(string key, out DateTime expireAt)
    {
        if (_tokens.TryGetValue(key, out var entry))
        {
            expireAt = entry.expireAt;
            return true;
        }

        expireAt = default;
        return false;
    }

    private async Task RunExpirationLoop()
    {
        while (!_loopCts.Token.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var expiredKeys = new List<string>();

            foreach (var kvp in _tokens)
                if (kvp.Value.expireAt <= now)
                    expiredKeys.Add(kvp.Key);

            foreach (var key in expiredKeys)
                if (_tokens.TryRemove(key, out var entry))
                    try
                    {
                        entry.onExpired.Invoke();
                    }
                    catch
                    {
                        /* ignorar errores en callback */
                    }

            await Task.Delay(_checkInterval, _loopCts.Token);
        }
    }
}
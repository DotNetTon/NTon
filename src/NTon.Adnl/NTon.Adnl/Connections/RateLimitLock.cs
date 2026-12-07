namespace NTon.Adnl.Connections;

public class RateLimitLock
{
    public int RateLimit { get; }
    public TimeSpan Window { get; }

    private readonly Lock _syncRoot = new();
    private readonly bool _enabled;
    private Task _delay = Task.CompletedTask;
    private int _requests;
    public RateLimitLock(int rateLimit, TimeSpan window)
    {
        if (window <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(window), "Must be greater than zero.");

        RateLimit = rateLimit;
        Window = window;
        _enabled = rateLimit > 0;
    }
    public Task WaitAsync()
    {
        if (_enabled)
        {
            lock (_syncRoot)
            {
                if (_requests++ == 0)
                    _delay = Task.Delay(Window).ContinueWith(_ => _requests = 0);
                else if (_requests > RateLimit)
                    return WaitAsync(_delay);
            }
        }

        return Task.CompletedTask;
    }
    private async Task WaitAsync(Task task)
    {
        await task.ConfigureAwait(false);
        await WaitAsync().ConfigureAwait(false);
    }
}
namespace NTon.Utils;

/// <summary>
/// Asynchronous locking tool.
/// </summary>
public class AsyncLock
{
    private readonly Queue<TaskCompletionSource> _waiters = new();
    private readonly Lock _mutex = new();
    private Task<Releaser> _cachedTask;
    private int _currentCount = 1;
    public AsyncLock() => _cachedTask = Task.FromResult(new Releaser(this));

    /// <summary>
    /// Start asynchronous locking.
    /// </summary>
    /// <returns><inheritdoc cref="Releaser" path="/summary"/></returns>
    public Task<Releaser> LockAsync()
    {
        lock (_mutex)
        {
            if (_currentCount > 0)
            {
                _currentCount--;

                return _cachedTask;
            }

            TaskCompletionSource waiter = new();
            _waiters.Enqueue(waiter);

            return waiter.Task.ContinueWith(
                (_, _) => new Releaser(this),
                null,
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default
            );
        }
    }
    internal void Release()
    {
        if (_waiters.Count > 0)
        {
            _waiters.Dequeue().SetResult();
        }
        else
        {
            _currentCount++;
            _cachedTask = Task.FromResult(new Releaser(this));
        }
    }

    /// <summary>
    /// An object to release an asynchronous lock on.
    /// </summary>
    /// <param name="toRelease"><inheritdoc cref="AsyncLock" path="/summary"/></param>
    public class Releaser : IDisposable
    {
        private readonly AsyncLock _toRelease;
        private bool _isDisposed;
        internal Releaser(AsyncLock toRelease) => _toRelease = toRelease;
        public void Dispose()
        {
            lock (_toRelease._mutex)
            {
                if (_isDisposed)
                    return;

                _isDisposed = true;
                _toRelease.Release();
            }

            GC.SuppressFinalize(this);
        }
    }
}
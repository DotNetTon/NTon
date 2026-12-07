using System.Runtime.ExceptionServices;
using System.Threading.Tasks.Sources;

namespace NTon.Adnl.Connections.Quic;

public class ValueTaskSource : IValueTaskSource
{
    public bool IsCompleted { get; private set; }

    private readonly Lock _syncRoot = new();
    private ManualResetValueTaskSourceCore<bool> _core = new() { RunContinuationsAsynchronously = true };
    private CancellationTokenRegistration _ctr;
    private bool _initialized;
    public bool TryInitialize(out ValueTask valueTask, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_syncRoot)
        {
            valueTask = new ValueTask(this, _core.Version);

            if (_initialized)
                return false;

            _initialized = true;

            if (cancellationToken.CanBeCanceled)
                _ctr = cancellationToken.UnsafeRegister(CancellationCallback, this);

            return true;
        }
    }
    public bool TrySetResult() => TryComplete();
    public bool TrySetException(Exception exception) => TryComplete(exception);
    public bool TrySetCanceled(CancellationToken cancellationToken = default)
        => TryComplete(new OperationCanceledException(cancellationToken));
    private bool TryComplete(Exception? exception = null)
    {
        CancellationTokenRegistration ctrToDispose = default;

        try
        {
            lock (_syncRoot)
            {
                if (IsCompleted)
                    return false;

                IsCompleted = true;
                ctrToDispose = _ctr;
                _ctr = default;

                if (exception is not null)
                {
                    _core.SetException(
                        exception.StackTrace is null
                            ? ExceptionDispatchInfo.SetCurrentStackTrace(exception)
                            : exception
                    );
                }
                else
                {
                    _core.SetResult(true);
                }

                return true;
            }
        }
        finally
        {
            ctrToDispose.Dispose();
        }
    }
    void IValueTaskSource.GetResult(short token) => _core.GetResult(token);
    ValueTaskSourceStatus IValueTaskSource.GetStatus(short token) => _core.GetStatus(token);
    void IValueTaskSource.OnCompleted(Action<object?> continuation, object? state, short token, ValueTaskSourceOnCompletedFlags flags)
        => _core.OnCompleted(continuation, state, token, flags);
    private static void CancellationCallback(object? state, CancellationToken cancellationToken)
    {
        if (state is not ValueTaskSource vts)
            return;

        vts.TrySetCanceled(cancellationToken);
    }
}
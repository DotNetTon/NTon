using System.Collections.Concurrent;
using NTon.Logging;

namespace NTon.Adnl.Tests.Helpers;

public sealed class TestLogger : ILogger
{
    public ICollection<string> Tasks => _setups.Keys;
    public IReadOnlyList<string> LoggedMessages => _loggerMessages.AsReadOnly();

    private readonly ConcurrentDictionary<string, SetupState> _setups = [];
    private readonly List<string> _loggerMessages = [];
    public void Log(LogLevel level, string message, Exception? exception = null)
    {
        lock (_loggerMessages)
            _loggerMessages.Add(message);

        if (_setups.TryRemove(message, out SetupState? setup))
            setup.Dispose();
    }
    public Task AssertLog(string message, int timeout = 1000)
    {
        lock (_setups)
        {
            SetupState setup = new(timeout);

            if (!_setups.TryAdd(message, setup))
            {
                setup.Dispose();

                throw new DuplicateWaitObjectException($"Message '{message}' is tracking already.");
            }

            return setup.Tcs.Task;
        }
    }
    private class SetupState : IDisposable
    {
        public TaskCompletionSource Tcs { get; }
        public CancellationTokenSource Cts { get; }

        private bool _isDisposed;
        public SetupState(int timeout)
        {
            Tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
            Cts = new(timeout);
            Cts.Token.Register(Tcs.SetCanceled);
        }
        public void Dispose()
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
                Cts.Dispose();
                Tcs.TrySetResult();
            }

            GC.SuppressFinalize(this);
        }
    }
}
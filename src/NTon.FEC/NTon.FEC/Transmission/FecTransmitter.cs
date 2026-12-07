using NTon.Logging;
using NTon.Utils;

namespace NTon.FEC;

/// <summary>
/// Represents a FEC transmission provider for TON blockchain network.
/// </summary>
public abstract class FecTransmitter : IFecTransmitter
{
    public Hash TransferId { get; }
    public IFecProtocol FecProtocol { get; }
    public int DataSize { get; }
    public DateTime StartTime { get; } = DateTime.UtcNow;
    public DateTime EndTime { get; private set; }
    public bool IsCompleted { get; private set; }
    protected ILogger? Logger { get; }

    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="FecTransmitter"/> class.
    /// </summary>
    /// <param name="transferId"><inheritdoc cref="IFecTransmitter.TransferId" path="/summary"/></param>
    /// <param name="fecProtocol"><inheritdoc cref="IFecTransmitter.FecProtocol" path="/summary"/></param>
    /// <param name="dataSize"><inheritdoc cref="IFecTransmitter.DataSize" path="/summary"/></param>
    /// <param name="loggerFactory">The logger factory.</param>
    /// <exception cref="ArgumentOutOfRangeException"/>
    protected FecTransmitter(
        Hash transferId,
        IFecProtocol fecProtocol,
        int dataSize,
        ILoggerFactory? loggerFactory = null
    )
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dataSize);

        TransferId = transferId;
        FecProtocol = fecProtocol;
        DataSize = dataSize;

#if DEBUG
        Logger = loggerFactory?.CreateLogger($"{GetType().Name}|{transferId.ToString(BytesEncoding.Base64)}");
        Logger?.Trace($"Start transferring {dataSize} bytes via '{FecProtocol.Name}' FEC protocol.");
#endif
    }
    public TimeSpan GetDuration() => EndTime - StartTime;
    protected void Complete()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            EndTime = DateTime.UtcNow;

#if DEBUG
            Logger?.Trace($"Transfer was completed in '{GetDuration()}' time.");
#endif
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
#if DEBUG
                if (!IsCompleted)
                    Logger?.Debug($"Transfer delayed on {DateTime.UtcNow - StartTime} seconds.");

                Logger?.Trace("Disposed.");
#endif
            }
        }
    }
}
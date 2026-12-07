namespace NTon.FEC;

/// <summary>
/// Exposes a FEC transmission provider for TON blockchain network.
/// </summary>
public interface IFecTransmitter : IDisposable
{
    /// <summary>
    /// The transfer ID.
    /// </summary>
    Hash TransferId { get; }

    /// <summary>
    /// The FEC protocol.
    /// </summary>
    IFecProtocol FecProtocol { get; }

    /// <summary>
    /// The data size to be transmitted.
    /// </summary>
    int DataSize { get; }

    /// <summary>
    /// The data transfer start date in UTC.
    /// </summary>
    DateTime StartTime { get; }

    /// <summary>
    /// The data transfer complete date in UTC.
    /// </summary>
    DateTime EndTime { get; }

    /// <summary>
    /// Indicates that transmission is completed.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Returns the time it took to complete the data transfer.
    /// </summary>
    /// <returns>The time it took to complete the data transfer.</returns>
    TimeSpan GetDuration();
}
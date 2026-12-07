namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// Provides a hint to MsQuic on how to optimize its thread scheduling operations.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_REGISTRATION_CONFIG.html"/>
public enum QuicExecutionProfile
{
    /// <summary>
    /// Indicates that scheduling should be generally optimized for reducing response latency.
    /// The default execution profile.
    /// </summary>
    LowLatency,

    /// <summary>
    /// Indicates that scheduling should be optimized for maximum single connection throughput.
    /// </summary>
    MaxThroughput,

    /// <summary>
    /// Indicates that minimal responsiveness is required by the scheduling logic.
    /// For instance, a background transfer or process.
    /// </summary>
    Scavenger,

    /// <summary>
    /// Indicates responsiveness is of paramount importance to the scheduler.
    /// </summary>
    RealTime
}
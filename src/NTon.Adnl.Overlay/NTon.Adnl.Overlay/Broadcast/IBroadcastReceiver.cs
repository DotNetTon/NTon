using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay;

public interface IBroadcastReceiver : IDisposable
{
    /// <summary>
    /// The broadcast ID hash.
    /// </summary>
    Hash BroadcastId { get; }

    /// <inheritdoc cref="IOverlayBroadcast.Source"/>
    IPublicKey Source { get; }

    /// <inheritdoc cref="IOverlayBroadcast.Certificate"/>
    IOverlayCertificate Certificate { get; }

    /// <summary>
    /// Date (UTC) the broadcast was received.
    /// </summary>
    DateTime StartTime { get; }

    /// <inheritdoc cref="IOverlayBroadcast.Date"/>
    int Date { get; }

    /// <summary>
    /// A hash of an all data that transmitting via broadcast.
    /// </summary>
    Hash DataHash { get; }

    /// <summary>
    /// Indicates that transmission is completed.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Broadcast check result.
    /// </summary>
    BroadcastCheckResult CheckResult { get; }

    /// <exception cref="BroadcastException"/>
    /// <inheritdoc cref="TLSchemaMap.DeserializeSchema{T}(ReadOnlySpan{byte})"/>
    T GetData<T>()
        where T : IDeserializableTLSchema;
}
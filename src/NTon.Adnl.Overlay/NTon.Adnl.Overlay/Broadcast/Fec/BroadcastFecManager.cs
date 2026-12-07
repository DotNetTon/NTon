using NTon.Adnl.Overlay.TL;
using NTon.Crypto.Ed25519;
using NTon.FEC.TL;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.Overlay;

public class BroadcastFecManager(IShardOverlay overlay, ILoggerFactory? loggerFactory = null) : IDisposable
{
    public int BroadcastsCount => _receivers.Count;
    public delegate void BroadcastReceived(BroadcastFecReceiver broadcastReceiver);
    public event BroadcastReceived OnBroadcastReceived = delegate { };

    private readonly ILogger? _logger = loggerFactory?.CreateLogger(nameof(BroadcastFecManager));
    private readonly BroadcastFecReceiverCollection _receivers = new(overlay);
    private bool _isDisposed;

    /// <summary>
    /// Processes an incoming FEC broadcast.
    /// </summary>
    /// <remarks>
    /// <para>If the <see cref="BroadcastFlag.AnySender"/> flag is not set,
    /// we do not check the <see cref="IOverlayBroadcast.Source"/>,
    /// since parts of the broadcast with different sources will have different broadcast IDs
    /// (see <see cref="BroadcastFecId"/>).</para>
    /// <para><see cref="BroadcastFecReceiver"/> should only receive broadcast messages
    /// with the ID specified in the <see cref="BroadcastFecReceiver.BroadcastId"/> property.</para>
    /// </remarks>
    /// <param name="broadcast">The FEC broadcast.</param>
    /// <param name="sender">The sender (not the <see cref="IOverlayBroadcast.Source"/>) of the broadcast.</param>
    /// <returns></returns>
    internal ITLSchema? PostBroadcast(BroadcastFec broadcast, IOverlayPeer sender)
    {
        if (broadcast.DataSize == 0 || broadcast.Data.Length != IFecType.DefaultSymbolSize)
            return null;

        Hash broadcastId = broadcast.GetTransferId();

        try
        {
            if (broadcast.VerifySign())
            {
                broadcast.Sender = sender.PublicKey;
                _receivers.GetOrAdd(broadcastId, broadcast, out BroadcastFecReceiver broadcastReceiver);

                if (broadcastReceiver.AddPart(broadcast))
                {
                    _ = Task.Factory.StartNew(() => ProcessReceivedBroadcast(broadcastReceiver));
                    sender.FecBroadcastStats.Notify();
                }

                if (broadcastReceiver.IsCompleted)
                    return new BroadcastFecCompleted { Hash = broadcastId };

                return new BroadcastFecReceived { Hash = broadcast.GetBroadcastIdHash() };
            }
        }
#if DEBUG
        catch (BroadcastException e) { _logger?.Debug(e.Message); }
        catch (Ed25519Exception e) { _logger?.Debug(e.Message); }
#else
                catch (BroadcastException) { }
                catch (Ed25519Exception) { }
#endif
        catch (Exception e)
        {
            _logger?.Error(nameof(PostBroadcast), e);
        }

        return null;
    }
    private void ProcessReceivedBroadcast(BroadcastFecReceiver broadcastReceiver)
    {
        try
        {
            OnBroadcastReceived(broadcastReceiver);
        }
        catch (Exception e)
        {
            _logger?.Error(nameof(ProcessReceivedBroadcast), e);
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _receivers.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}
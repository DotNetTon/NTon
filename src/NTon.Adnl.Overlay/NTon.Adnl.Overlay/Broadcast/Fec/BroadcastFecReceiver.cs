using System.Security.Cryptography;
using System.Threading.Channels;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;
using NTon.FEC;
using NTon.Logging;
using NTon.TL;

namespace NTon.Adnl.Overlay;

public class BroadcastFecReceiver : FecReceiver, IBroadcastReceiver, IAsyncDisposable
{
    public Hash BroadcastId => TransferId;
    public IPublicKey Source { get; }
    public IOverlayCertificate Certificate { get; }
    public Hash DataHash { get; }
    public int Date { get; }
    public BroadcastCheckResult CheckResult { get; }

    /// <inheritdoc cref="IOverlayBroadcast.AnySenderAllowed"/>
    public bool AnySenderAllowed { get; }

    private readonly CancellationTokenSource? _cts;
    private readonly Channel<BroadcastFec>? _propagateChannel;
    private readonly Task? _propagateTask;
    private bool _isDisposed;
    public BroadcastFecReceiver(
        BroadcastFec broadcast,
        BroadcastCheckResult checkResult,
        IReadOnlyList<IOverlayPeer> neighbors,
        ILoggerFactory? loggerFactory = null
    ) : base(broadcast.GetTransferId(), broadcast.FecType.FecProtocol, broadcast.DataSize, loggerFactory)
    {
        Source = broadcast.Source;
        Certificate = broadcast.Certificate;
        DataHash = broadcast.DataHash;
        Date = broadcast.Date;
        CheckResult = checkResult;
        AnySenderAllowed = broadcast.AnySenderAllowed;

        if (neighbors.Count > 0)
        {
            _cts = new();
            _propagateChannel = Channel.CreateUnbounded<BroadcastFec>(new()
            {
                AllowSynchronousContinuations = false,
                SingleWriter = false,
                SingleReader = true
            });
            _propagateTask = PropagateWorker(neighbors);
        }
    }
    public bool AddPart(BroadcastFec broadcast)
    {
        if (_propagateChannel is not null)
        {
            if (!_propagateChannel.Writer.TryWrite(broadcast))
                Logger?.Warn("Broadcast not propagated.");
        }

        return AddSymbol(broadcast.SeqNo, broadcast.Data, false);
    }
    public T GetData<T>()
        where T : IDeserializableTLSchema
    {
        byte[] data = Decode();
        Span<byte> hash = stackalloc byte[Hash.BytesSize];

        SHA256.HashData(data, hash);

        if (!hash.SequenceEqual(DataHash.AsSpan()))
            throw new BroadcastException("The hash of the received data is not equals to broadcast data hash.");

        return TLSchemaMap.DeserializeSchema<T>(data);
    }
    private async Task PropagateWorker(IReadOnlyList<IOverlayPeer> neighbors)
    {
        ChannelReader<BroadcastFec> reader = _propagateChannel!.Reader;
        int neighborsCount = neighbors.Count;
        CancellationToken cancellationToken = _cts!.Token;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync(CancellationToken.None).ConfigureAwait(false))
                continue;

            while (reader.TryRead(out BroadcastFec? broadcast))
            {
                for (int i = 0; i < neighborsCount; i++)
                {
                    IOverlayPeer client = neighbors[i];

                    try
                    {
                        await client.SendBroadcast(broadcast, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) { }
                    catch (ObjectDisposedException) { }
                    catch (Exception e)
                    {
                        Logger?.Error(nameof(PropagateWorker), e);
                    }
                }

                await Task.Delay(20, CancellationToken.None).ConfigureAwait(false);
            }
        }
    }
    public override string ToString()
    {
        return $"DataHash: {DataHash.ToString(Utils.BytesEncoding.Base64)}, {base.ToString()}";
    }
    public async ValueTask DisposeAsync()
    {
        Dispose(true);

        if (_propagateTask is not null)
            await _propagateTask.ConfigureAwait(false);

        GC.SuppressFinalize(this);
    }
    protected override void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                _propagateChannel?.Writer.Complete();

                if (_cts is not null)
                {
                    _cts.Cancel();
                    _cts.Dispose();
                }
            }
        }

        base.Dispose(disposing);
    }
}
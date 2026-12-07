using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonConsole.V2;

public class TonApiBlocksStream : TonApiStream, IBlocksStream
{
    public event IBlocksStream.BlockEvent OnBlock = delegate { };

    private readonly BlockSubscription _subscription;
    public TonApiBlocksStream(TonApiClient tonApiClient) : base(tonApiClient)
    {
        _subscription = tonApiClient.Streaming.BlockSubscription;
    }
    protected override Task SubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived += OnTnApiBlock;

        return _subscription.Subscribe(0, cancellationToken);
    }
    protected override Task UnsubscribeData(CancellationToken cancellationToken)
        => _subscription.UnsubscribeAll(cancellationToken);
    private void OnTnApiBlock(TonApiBlockIdExt blockIdExt) => OnBlock(blockIdExt);
}
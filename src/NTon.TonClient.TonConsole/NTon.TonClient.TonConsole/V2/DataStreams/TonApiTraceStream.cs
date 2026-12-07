using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonConsole.V2.DataStreams;

public class TonApiTraceStream : TonApiStream, IDataStream
{
    public event TraceSubscription.DataReceived OnTrace = delegate { };

    private readonly TraceSubscription _subscription;
    public TonApiTraceStream(TonApiClient tonApiClient) : base(tonApiClient)
    {
        _subscription = Client.Streaming.TraceSubscription;
        _subscription.OnDataReceived += OnTrace;
    }
    protected override Task SubscribeData(CancellationToken cancellationToken)
        => _subscription.Subscribe([], cancellationToken);
    protected override Task UnsubscribeData(CancellationToken cancellationToken)
        => _subscription.UnsubscribeAll(cancellationToken);

}
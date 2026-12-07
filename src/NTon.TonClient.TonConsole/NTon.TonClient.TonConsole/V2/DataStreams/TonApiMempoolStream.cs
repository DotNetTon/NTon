using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonConsole.V2;

public class TonApiMempoolStream : TonApiStream, IMempoolStream
{
    public event IMempoolStream.MessageEvent OnMessage = delegate { };

    private readonly MempoolSubscription _subscription;
    public TonApiMempoolStream(TonApiClient tonApiClient) : base(tonApiClient)
    {
        _subscription = Client.Streaming.MempoolSubscription;
    }
    protected override Task SubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived += OnMempoolMessage;

        return _subscription.Subscribe(null, cancellationToken);
    }
    protected override Task UnsubscribeData(CancellationToken cancellationToken)
    {
        _subscription.OnDataReceived -= OnMempoolMessage;

        return _subscription.UnsubscribeAll(cancellationToken);
    }
    private void OnMempoolMessage(MempoolSubscription.RawMessage message)
        => OnMessage(message.GetMessage());
}
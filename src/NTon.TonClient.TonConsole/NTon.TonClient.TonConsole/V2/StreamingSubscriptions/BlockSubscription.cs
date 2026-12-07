namespace NTon.TonClient.TonConsole.V2;

public class BlockSubscription(TonApiWebSocketClient client)
    : StreamingSubscription<int?, TonApiBlockIdExt>(client)
{
    public override string SubscribeName => "subscribe_block";
    public override string UnsubscribeName => "unsubscribe_block";
    public override string NotifyName => "block";
    public Task Subscribe(CancellationToken cancellationToken = default) => Subscribe(null, cancellationToken);

    /// <summary>
    /// Starts streaming new blocks that involve any of the <paramref name="workchain"/>.
    /// </summary>
    /// <param name="workchain">A workchain ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonApiWebSocketClient.ExecuteRequest(string, IEnumerable{object}?, CancellationToken)" path="/exception"/>
    protected override async Task InternalSubscribe(int? workchain, CancellationToken cancellationToken = default)
    {
        await ProcessSubscribe(workchain, cancellationToken).ConfigureAwait(false);

        Params = workchain;
    }
    protected override async Task InternalUnsubscribe(int? workchain, CancellationToken cancellationToken = default)
    {
        await Client.ExecuteRequest(UnsubscribeName, cancellationToken: cancellationToken).ConfigureAwait(false);

        Params = null;
    }
    protected override Task ProcessSubscribe(int? workchain, CancellationToken cancellationToken)
    {
        IEnumerable<object>? @params = null;

        if (workchain is not null)
            @params = ["workchain=" + workchain];

        return Client.ExecuteRequest(SubscribeName, @params, cancellationToken);
    }
}
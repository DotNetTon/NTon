namespace NTon.TonClient.TonStream.V1;

public class BlockSubscription(TonStreamWebSocketClient client)
    : StreamingSubscription<BlockSubscriptionParams, BlockNotification>(client)
{
    public override string NotificationMethodName => SubscriptionName.Block;

    /// <summary>
    /// Starts streaming new blocks that involve any of the params.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonStreamWebSocketClient.ExecuteRequest(string, object?, CancellationToken)" path="/exception"/>
    public Task Subscribe(CancellationToken cancellationToken = default) => Subscribe(default, cancellationToken);
}
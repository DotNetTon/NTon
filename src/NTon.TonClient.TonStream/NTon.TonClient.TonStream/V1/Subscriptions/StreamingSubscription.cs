using System.Text.Json;
using NTon.Utils;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TParams"></typeparam>
/// <typeparam name="TData">The type of data that is transmitted in this subscription.</typeparam>
public abstract class StreamingSubscription<TParams, TData> : IStreamingSubscription
    where TData : notnull
{
    /// <summary>
    /// The JSON RPC method name of the API notification.
    /// </summary>
    public abstract string NotificationMethodName { get; }
    public bool Subscribed { get; private set; }
    public bool Disconnected { get; private set; }
    public TParams? Params { get; private set; }
    public event DataReceived OnDataReceived = delegate { };
    public delegate void DataReceived(TData data);
    protected TonStreamWebSocketClient Client { get; }

    private readonly AsyncLock _lock = new();
    internal StreamingSubscription(TonStreamWebSocketClient client) => Client = client;

    /// <summary>
    /// Starts streaming traces that involve any of the given list of <paramref name="params"/>.
    /// </summary>
    /// <param name="params">List of parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonStreamWebSocketClient.ExecuteRequest(string, object?, CancellationToken)" path="/exception"/>
    public async Task Subscribe(TParams @params, CancellationToken cancellationToken = default)
    {
        if (Subscribed && Params is not null && Params.Equals(@params))
            return;

        using (await _lock.LockAsync().ConfigureAwait(false))
        {
            if (!Client.IsConnected)
                await Client.ConnectAsync(cancellationToken).ConfigureAwait(false);

            Params = await Client.ExecuteRequest<TParams>(
                StreamingMethod.Subscribe,
                @params,
                cancellationToken
            ).ConfigureAwait(false);
            Disconnected = false;
            Subscribed = true;
        }
    }
    public async Task Unsubscribe(TParams @params, CancellationToken cancellationToken = default)
    {
        if (!Subscribed)
            return;

        if (@params is null || @params.Equals(Params))
        {
            await UnsubscribeAll(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            using (await _lock.LockAsync().ConfigureAwait(false))
            {
                Params = await Client.ExecuteRequest<TParams>(
                    StreamingMethod.Unsubscribe,
                    @params,
                    cancellationToken
                ).ConfigureAwait(false);
                Subscribed = Params?.Equals(default(TParams)) == true;
            }
        }
    }

    /// <summary>
    /// Stops streaming started via <see cref="Subscribe(TParams, CancellationToken)"/>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonStreamWebSocketClient.ExecuteRequest(string, object?, CancellationToken)" path="/exception"/>
    public virtual async Task UnsubscribeAll(CancellationToken cancellationToken = default)
    {
        if (!Subscribed)
            return;

        using (await _lock.LockAsync().ConfigureAwait(false))
        {
            if (!Disconnected)
            {
                try
                {
                    await Client.ExecuteRequest<TParams>(
                        StreamingMethod.Unsubscribe,
                        default(TParams),
                        cancellationToken: cancellationToken
                    ).ConfigureAwait(false);
                }
                catch (InvalidOperationException) { /* Confirm unsubscription if disconnected */ }
            }

            Disconnected = false;
            Subscribed = false;
            Params = default;
        }
    }
    protected virtual void PostData(TData data) => OnDataReceived(data);
    async Task IStreamingSubscription.ReSubscribe()
    {
        if (Disconnected)
        {
            using (await _lock.LockAsync().ConfigureAwait(false))
            {
                await Subscribe(Params!, CancellationToken.None).ConfigureAwait(false);

                Disconnected = false;
            }
        }
    }
    void IStreamingSubscription.PostNotify(JsonElement data, JsonSerializerOptions serializerOptions)
    {
        TData? obj = data.Deserialize<TData>(serializerOptions);

        if (obj is not null)
            PostData(obj);
    }
    void IStreamingSubscription.OnDisconnect()
    {
        if (Subscribed)
            Disconnected = true;
    }
}
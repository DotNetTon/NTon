using System.Text.Json;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// 
/// </summary>
/// <typeparam name="TParams"></typeparam>
/// <typeparam name="TData">The type of data that is transmitted in this subscription.</typeparam>
public abstract class StreamingSubscription<TParams, TData> : IStreamingSubscription
    where TData : notnull
{
    /// <summary>
    /// The JSON RPC method name of the API subscribe method.
    /// </summary>
    public abstract string SubscribeName { get; }

    /// <summary>
    /// The JSON RPC method name of the API unsubscribe method.
    /// </summary>
    public abstract string UnsubscribeName { get; }

    /// <summary>
    /// The JSON RPC method name of the API notification.
    /// </summary>
    public abstract string NotifyName { get; }
    public bool Subscribed { get; private set; }
    public bool Disconnected { get; private set; }
    public virtual TParams? Params { get; protected set; }
    public event DataReceived OnDataReceived = delegate { };
    public delegate void DataReceived(TData data);
    protected TonApiWebSocketClient Client { get; }

    private readonly AsyncLock _lock = new();
    internal StreamingSubscription(TonApiWebSocketClient client) => Client = client;

    /// <summary>
    /// Starts streaming traces that involve any of the given list of <paramref name="params"/>.
    /// </summary>
    /// <param name="params">List of parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonApiWebSocketClient.ExecuteRequest(string, IEnumerable{object}?, CancellationToken)" path="/exception"/>
    public async Task Subscribe(TParams @params, CancellationToken cancellationToken = default)
    {
        if (Subscribed && @params is not null && Params is not null && Params.Equals(@params))
            return;

        using (await _lock.LockAsync().ConfigureAwait(false))
        {
            await InternalSubscribe(@params, cancellationToken).ConfigureAwait(false);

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
                await InternalUnsubscribe(@params, cancellationToken).ConfigureAwait(false);
        }
    }
    protected abstract Task InternalSubscribe(TParams @params, CancellationToken cancellationToken);
    protected abstract Task ProcessSubscribe(TParams @params, CancellationToken cancellationToken);
    protected abstract Task InternalUnsubscribe(TParams @params, CancellationToken cancellationToken);

    /// <summary>
    /// Stops streaming started via <see cref="Subscribe(TParams, CancellationToken)"/>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <inheritdoc cref="TonApiWebSocketClient.ExecuteRequest(string, IEnumerable{object}?, CancellationToken)" path="/exception"/>
    public virtual async Task UnsubscribeAll(CancellationToken cancellationToken = default)
    {
        if (!Subscribed)
            return;

        using (await _lock.LockAsync().ConfigureAwait(false))
            await ProcessUnsubscribeAll(cancellationToken).ConfigureAwait(false);
    }
    protected virtual async Task ProcessUnsubscribeAll(CancellationToken cancellationToken)
    {
        if (!Disconnected)
        {
            try
            {
                await Client.ExecuteRequest(UnsubscribeName, cancellationToken: cancellationToken).ConfigureAwait(false);
            }
            catch (InvalidOperationException) { /* Confirm unsubscription if disconnected */ }
        }

        Disconnected = false;
        Subscribed = false;
        Params = default;
    }
    protected virtual void PostData(TData data) => OnDataReceived(data);
    async Task IStreamingSubscription.ReSubscribe()
    {
        if (Disconnected)
        {
            using (await _lock.LockAsync().ConfigureAwait(false))
            {
                await ProcessSubscribe(Params!, CancellationToken.None).ConfigureAwait(false);

                Disconnected = false;
            }
        }
    }
    void IStreamingSubscription.PostNotify(JsonElement data)
    {
        TData? obj = data.Deserialize<TData>();

        if (obj is not null)
            PostData(obj);
    }
    void IStreamingSubscription.OnDisconnect()
    {
        if (Subscribed)
            Disconnected = true;
    }
}
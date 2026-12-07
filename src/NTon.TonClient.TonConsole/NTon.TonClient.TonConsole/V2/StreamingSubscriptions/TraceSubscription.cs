using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public class TraceSubscription(TonApiWebSocketClient client)
    : StreamingSubscription<IEnumerable<IAddress>, TraceSubscription.Trace>(client)
{
    public override string SubscribeName => "subscribe_trace";
    public override string UnsubscribeName => "unsubscribe_trace";
    public override string NotifyName => "trace";
    public override IEnumerable<IAddress>? Params
    {
        get => base.Params;
        protected set
        {
            _params.Clear();

            if (value is not null)
            {
                foreach (IAddress address in value)
                    _params.Add(address);
            }

            base.Params = value;
        }
    }

    private readonly HashSet<IAddress> _params = new(new AddressEqualityComparer());

    /// <param name="address">List of addresses.</param>
    /// <inheritdoc cref="Subscribe(IEnumerable{IAddress}, CancellationToken)" path="/exception"/>
    public Task Subscribe(IAddress address, CancellationToken cancellationToken = default)
        => Subscribe([address], cancellationToken);
    protected override async Task InternalSubscribe(IEnumerable<IAddress> addresses, CancellationToken cancellationToken)
    {
        if (!addresses.Any())
            throw new ArgumentException("The parameters cannot be empty.", nameof(addresses));

        bool modified = false;

        foreach (IAddress address in addresses)
        {
            if (_params.Add(address))
                modified = true;
        }

        if (!modified)
            return;

        await ProcessSubscribe(_params, cancellationToken).ConfigureAwait(false);

        base.Params = _params;
    }
    protected override async Task InternalUnsubscribe(IEnumerable<IAddress> addresses, CancellationToken cancellationToken)
    {
        if (!addresses.Any())
            throw new ArgumentException("The parameters cannot be empty.", nameof(addresses));

        bool modified = false;

        foreach (IAddress address in addresses)
        {
            if (_params.Remove(address))
                modified = true;
        }

        if (!modified)
            return;

        if (_params.Count > 0)
        {
            try
            {
                await ProcessSubscribe(_params, cancellationToken).ConfigureAwait(false);
            }
            catch (InvalidOperationException) { /* Confirm unsubscription if disconnected */ }

            base.Params = _params;
        }
        else
        {
            await ProcessUnsubscribeAll(cancellationToken).ConfigureAwait(false);
        }
    }
    protected override Task ProcessSubscribe(IEnumerable<IAddress> addresses, CancellationToken cancellationToken)
    {
        return Client.ExecuteRequest(
            SubscribeName,
            addresses.Select(x => x.ToFriendlyString()),
            cancellationToken
        );
    }
    public readonly record struct Trace
    {
        [JsonPropertyName("accounts")]
        public IReadOnlyList<Address> Accounts { get; init; }

        [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
        [JsonPropertyName("hash")]
        public Hash Hash { get; init; }
    }
}
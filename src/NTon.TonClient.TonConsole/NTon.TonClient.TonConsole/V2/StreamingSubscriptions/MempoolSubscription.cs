using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

public class MempoolSubscription(TonApiWebSocketClient client)
    : StreamingSubscription<IEnumerable<IAddress>?, MempoolSubscription.RawMessage>(client)
{
    public override string SubscribeName => "subscribe_mempool";
    public override string UnsubscribeName => "unsubscribe_mempool";
    public override string NotifyName => "mempool_message";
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
    private BoC _lastBoc = Cell.Empty.ToBoC();
    public Task Subscribe(CancellationToken cancellationToken = default) => Subscribe(null, cancellationToken);
    protected override async Task InternalSubscribe(IEnumerable<IAddress>? addresses, CancellationToken cancellationToken)
    {
        bool modified = false;
        IEnumerable<IAddress>? newParams = null;

        if (addresses is null)
        {
            if (!Subscribed || Params is not null)
                modified = true;
        }
        else
        {
            if (!addresses.Any())
                throw new ArgumentException("The parameters cannot be empty.", nameof(addresses));

            foreach (IAddress address in addresses)
            {
                if (_params.Add(address))
                    modified = true;
            }

            newParams = _params.Count > 0 ? _params : null;
        }

        if (!modified)
            return;

        await ProcessSubscribe(newParams, cancellationToken).ConfigureAwait(false);

        base.Params = newParams;
    }
    protected override async Task InternalUnsubscribe(IEnumerable<IAddress>? addresses, CancellationToken cancellationToken)
    {
        bool modified = false;

        if (addresses is not null)
        {
            if (!addresses.Any())
                throw new ArgumentException("The parameters cannot be empty.", nameof(addresses));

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

                return;
            }
        }

        await ProcessUnsubscribeAll(cancellationToken).ConfigureAwait(false);
    }
    protected override Task ProcessSubscribe(IEnumerable<IAddress>? addresses, CancellationToken cancellationToken)
    {
        IEnumerable<object>? @params = null;

        if (addresses is not null)
            @params = ["accounts=" + string.Join(',', addresses)];

        return Client.ExecuteRequest(SubscribeName, @params, cancellationToken);
    }
    protected override void PostData(RawMessage data)
    {
        /*if (_lastBoc.DataEquals(data.BoC))
            return;

        _lastBoc = data.BoC;*/
        base.PostData(data);
    }
    public readonly struct RawMessage
    {
        [JsonPropertyName("boc")]
        public BoC BoC { get; init; }
        public Message GetMessage() => BoC.RootCells[0].Load<Message>();
    }
}
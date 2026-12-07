using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

public class AccountSubscription(TonApiWebSocketClient client)
    : StreamingSubscription<IEnumerable<SubscribeAccountParam>, AccountSubscription.Transaction>(client)
{
    public override string SubscribeName => "subscribe_account";
    public override string UnsubscribeName => "unsubscribe_account";
    public override string NotifyName => "account_transaction";

    /// <param name="address"></param>
    /// <inheritdoc cref="InternalSubscribe(IEnumerable{SubscribeAccountParam}, CancellationToken)" path="/exception"/>
    public Task Subscribe(SubscribeAccountParam address, CancellationToken cancellationToken = default)
        => Subscribe([address], cancellationToken);
    public Task Unsubscribe(SubscribeAccountParam address, CancellationToken cancellationToken = default)
        => Unsubscribe([address], cancellationToken);
    protected override async Task InternalSubscribe(
        IEnumerable<SubscribeAccountParam> accounts,
        CancellationToken cancellationToken
    )
    {
        if (!accounts.Any())
            throw new ArgumentException("The parameters cannot be empty.", nameof(accounts));

        if (Params is not null)
        {
            List<SubscribeAccountParam> @params = [.. Params];
            bool modified = false;

            foreach (SubscribeAccountParam newParam in accounts)
            {
                bool finded = false;

                for (int i = 0; i < @params.Count; i++)
                {
                    SubscribeAccountParam existsParam = @params[i];

                    if (existsParam.Address.AddressEquals(newParam.Address))
                    {
                        finded = true;

                        if (!existsParam.EqualsOtherParams(newParam))
                        {
                            @params[i] = newParam;
                            modified = true;
                        }
                    }
                }

                if (!finded)
                {
                    @params.Add(newParam);
                    modified = true;
                }
            }

            if (!modified)
                return;

            accounts = @params;
        }

        await ProcessSubscribe(accounts, cancellationToken).ConfigureAwait(false);

        Params = accounts;
    }
    protected override async Task InternalUnsubscribe(
        IEnumerable<SubscribeAccountParam> accounts,
        CancellationToken cancellationToken
    )
    {
        if (!accounts.Any())
            throw new ArgumentException("The parameters cannot be empty.", nameof(accounts));

        List<SubscribeAccountParam> @params = [.. Params!];
        bool modified = false;

        foreach (SubscribeAccountParam param in accounts)
        {
            int index = @params.FindIndex(x => x.Address.AddressEquals(param.Address));

            if (index >= 0)
            {
                @params.RemoveAt(index);
                modified = true;
            }
        }

        if (!modified)
            return;

        if (@params.Count > 0)
        {
            try
            {
                await ProcessSubscribe(@params, cancellationToken).ConfigureAwait(false);
            }
            catch (InvalidOperationException) { /* Confirm unsubscription if disconnected */ }

            Params = @params.AsReadOnly();
        }
        else
        {
            await ProcessUnsubscribeAll(cancellationToken).ConfigureAwait(false);
        }
    }
    protected override Task ProcessSubscribe(IEnumerable<SubscribeAccountParam> @params, CancellationToken cancellationToken)
        => Client.ExecuteRequest(SubscribeName, @params.Select(x => x.Serialize()), cancellationToken);
    public readonly record struct Transaction
    {
        [JsonPropertyName("account_id")]
        public Address Account { get; init; }

        [JsonPropertyName("lt")]
        public ulong Lt { get; init; }

        [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
        [JsonPropertyName("tx_hash")]
        public Hash TxHash { get; init; }
    }
}
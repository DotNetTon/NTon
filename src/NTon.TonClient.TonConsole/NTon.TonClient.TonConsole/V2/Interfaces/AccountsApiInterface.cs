using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Accounts service provide API access to structured account information within the TON network.
/// Allows retrieval of data such as balance, transaction history, DNS, multisigs, NFTs, Jettons,
/// and other account-related details without dealing with low-level specifics.
/// All data is regularly updated and can be used to build applications that require accurate and up-to-date account information.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/accounts"/>
public class AccountsApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "accounts";

    /// <summary>
    /// Get human-friendly information about several accounts without low-level details.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of accounts.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccounts"/>
    public async Task<IReadOnlyList<TonApiAccount>> Accounts(
        AccountsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        Accounts response = await PostJsonAsync<Accounts>(
            request.GetData().ToUrlParams("_bulk"),
            new AccountIds { List = request.Addresses },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get human-friendly information about an account without low-level details.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccount"/>
    public Task<TonApiAccount> Account(IAddress address, CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiAccount>(address.ToFriendlyString(), cancellationToken: cancellationToken);

    /// <summary>
    /// Get account's domains.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of account's domains.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-accountDnsBackResolve"/>
    public async Task<IReadOnlyList<string>> DnsBackResolve(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        Domains response = await GetJsonAsync<Domains>(
            $"{address.ToFriendlyString()}/dns/backresolve",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get all Jettons balances by owner address.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountJettonsBalancesRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account Jettons balances.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountJettonsBalances"/>
    public async Task<IReadOnlyList<JettonBalance>> JettonsBalances(
        AccountJettonsBalancesRequest request,
        CancellationToken cancellationToken = default
    )
    {
        JettonsBalances response = await GetJsonAsync<JettonsBalances>(
            $"{request.Address.ToFriendlyString()}/jettons",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get Jetton balance by owner address.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountJettonBalanceRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account Jetton balance.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountJettonBalance"/>
    public Task<JettonBalance> JettonBalance(
        AccountJettonBalanceRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<JettonBalance>(
            $"{request.Address.ToFriendlyString()}/jettons/{request.JettonAddress.ToFriendlyString()}",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get the transfer Jettons history for account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountJettonsHistoryRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the Jettons events history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountJettonsHistory"/>
    public Task<AccountEvents> JettonsHistory(
        AccountJettonsHistoryRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"{request.Address.ToFriendlyString()}/jettons/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Get the transfer Jetton history for account and Jetton.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountJettonHistoryByIdRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the Jetton events history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountJettonHistoryByID"/>
    public Task<AccountEvents> JettonHistoryById(
        AccountJettonHistoryByIdRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"{request.Address.ToFriendlyString()}/jettons/{request.JettonAddress.ToFriendlyString()}/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Get all NFT items by owner address.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountNftItemsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account NFT items.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountNftItems"/>
    public async Task<IReadOnlyList<TonApiNftItem>> NftItems(
        AccountNftItemsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        NftItems response = await GetJsonAsync<NftItems>(
            $"{request.Address.ToFriendlyString()}/nfts",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get events for an account.
    /// Each event is built on top of a trace which is a series of transactions caused by one inbound message.
    /// TonAPI looks for known patterns inside the trace and splits the trace into actions,
    /// where a single action represents a meaningful high-level operation like a Jetton Transfer or an NFT Purchase.
    /// Actions are expected to be shown to users.
    /// It is advised not to build any logic on top of actions because actions can be changed at any time.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountEventsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's events.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountEvents"/>
    public Task<AccountEvents> Events(AccountEventsRequest request, CancellationToken cancellationToken = default)
    {
        return GetJsonAsync<AccountEvents>(
            $"{request.Address.ToFriendlyString()}/events",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Get event for an account by event ID.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountEventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's event.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountEvent"/>
    public Task<AccountEvent> Event(AccountEventRequest request, CancellationToken cancellationToken = default)
    {
        return GetJsonAsync<AccountEvent>(
            $"{request.Address.ToFriendlyString()}/events/{request.EventId}",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Get traces for account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountTracesRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's traces.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountTraces"/>
    public async Task<IReadOnlyList<TraceID>> Traces(
        AccountTracesRequest request,
        CancellationToken cancellationToken = default
    )
    {
        TraceIDs response = await GetJsonAsync<TraceIDs>(
            $"{request.Address.ToFriendlyString()}/traces",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get all subscriptions by wallet address.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of subscriptions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountSubscriptions"/>
    public async Task<IReadOnlyList<Subscription>> Subscriptions(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        Subscriptions response = await GetJsonAsync<Subscriptions>(
            $"{address.ToFriendlyString()}/subscriptions",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Update internal cache for a particular account.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-reindexAccount"/>
    public Task Reindex(IAddress address, CancellationToken cancellationToken = default)
        => PostAsync($"{address.ToFriendlyString()}/reindex", cancellationToken: cancellationToken);

    /// <summary>
    /// Search by account domain name.
    /// </summary>
    /// <param name="name">The domain name.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the found accounts.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-searchAccounts"/>
    public async Task<IReadOnlyList<FoundAccount>> Search(string name, CancellationToken cancellationToken = default)
    {
        FoundAccounts response = await GetJsonAsync<FoundAccounts>(
            "search",
            data: [new("name", name)],
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get expiring account .ton DNS.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountDnsExpiringRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's expiring .ton DNS.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountDnsExpiring"/>
    public async Task<IReadOnlyList<DnsExpiringItem>> DnsExpiring(
        AccountDnsExpiringRequest request,
        CancellationToken cancellationToken = default
    )
    {
        DnsExpiring response = await GetJsonAsync<DnsExpiring>(
            $"{request.Address.ToFriendlyString()}/dns/expiring",
            data: request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get public key by account address.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's public key.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountPublicKey"/>
    public async Task<ByteArray> PublicKey(IAddress address, CancellationToken cancellationToken = default)
    {
        PublicKey response = await GetJsonAsync<PublicKey>(
            $"{address.ToFriendlyString()}/publickey",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Key;
    }

    /// <summary>
    /// Get account's multisigs.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's multisigs.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountMultisigs"/>
    public async Task<IReadOnlyList<Multisig>> Multisigs(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        Multisigs response = await GetJsonAsync<Multisigs>(
            $"{address.ToFriendlyString()}/multisigs",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get account's balance change.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountDiffRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's balance change.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountDiff"/>
    public async Task<Grams> Diff(AccountDiffRequest request, CancellationToken cancellationToken = default)
    {
        AccountDiff response = await GetJsonAsync<AccountDiff>(
            $"{request.Address.ToFriendlyString()}/diff",
            data: request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.BalanceChange;
    }

    /// <summary>
    /// Get the transfer history of extra currencies for an account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountExtraCurrencyHistoryByIdRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account extra currency events history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-getAccountExtraCurrencyHistoryByID"/>
    public Task<AccountEvents> ExtraCurrencyHistoryById(
        AccountExtraCurrencyHistoryByIdRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"{request.Address.ToFriendlyString()}/extra-currency/{request.Id}/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToAccountEventRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated message to account.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Accounts-emulateMessageToAccountEvent"/>
    public Task<AccountEvent> EmulateMessageToAccountEvent(
        EmulateMessageToAccountEventRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<AccountEvent>(
            request.GetData().ToUrlParams($"{request.Address.ToFriendlyString()}/events/emulate"),
            new BoCBodyRequest { BoC = request.BoC },
            request.GetHeaders(),
            cancellationToken
        );
    }
}
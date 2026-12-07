namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The Jettons service provides access to fungible tokens on the TON blockchain.
/// This service enables retrieval of detailed information about fungible tokens, including balances, transaction history, and metadata.
/// Jettons are digital assets that can be transferred between users and used as a medium of exchange within the TON ecosystem.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/jettons"/>
public class JettonsApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "jettons";

    /// <summary>
    /// Get a list of all indexed Jetton masters in the blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="JettonsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of Jettons.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettons"/>
    public async Task<IReadOnlyList<JettonInfo>> Jettons(
        JettonsRequest request = default,
        CancellationToken cancellationToken = default
    )
    {
        Jettons response = await RestClient.GetJsonAsync<Jettons>(
            Folder,
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get Jetton metadata by Jetton master address.
    /// </summary>
    /// <param name="address">The Jetton master address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the Jetton info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettonInfo"/>
    public Task<JettonInfo> Info(IAddress address, CancellationToken cancellationToken = default)
        => GetJsonAsync<JettonInfo>(address.ToFriendlyString(), cancellationToken: cancellationToken);

    /// <summary>
    /// Get Jetton metadata items by Jetton master addresses.
    /// </summary>
    /// <param name="addresses">The list of Jetton master addresses.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of Jettons.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettonInfosByAddresses"/>
    public async Task<IReadOnlyList<JettonInfo>> InfosByAddresses(
        IEnumerable<IAddress> addresses,
        CancellationToken cancellationToken = default
    )
    {
        Jettons response = await PostJsonAsync<Jettons>(
            "_bulk",
            data: new AccountIds { List = addresses },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get Jetton's holders.
    /// </summary>
    /// <param name="request"><inheritdoc cref="JettonHoldersRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of Jetton's holders.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettonHolders"/>
    public Task<JettonHolders> Holders(JettonHoldersRequest request, CancellationToken cancellationToken = default)
    {
        return GetJsonAsync<JettonHolders>(
            $"{request.Address.ToFriendlyString()}/holders",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get Jetton's custom payload and state init required for transfer.
    /// </summary>
    /// <param name="request"><inheritdoc cref="JettonTransferPayloadRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the Jetton's custom payload.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettonTransferPayload"/>
    public Task<JettonTransferPayload> TransferPayload(
        JettonTransferPayloadRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<JettonTransferPayload>(
            $"{request.JettonAddress.ToFriendlyString()}/transfer/{request.Address.ToFriendlyString()}/payload",
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get only Jetton transfers in the event.
    /// </summary>
    /// <param name="request"><inheritdoc cref="JettonsEventsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the event.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Jettons-getJettonsEvents"/>
    public Task<TonApiEvent> Events(
        JettonsEventsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.GetJsonAsync<TonApiEvent>(
            $"events/{request.EventId}/jettons",
            headers: request.GetHeaders(),
            cancellationToken: cancellationToken
        );
    }
}
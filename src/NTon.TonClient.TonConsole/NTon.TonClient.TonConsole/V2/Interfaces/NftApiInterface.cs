namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The NFT service provides access to non-fungible tokens (NFTs) on the TON blockchain.
/// This service enables retrieval of detailed information about NFTs, including metadata, ownership, and transaction history.
/// NFTs are unique digital assets that represent ownership of various items, such as collectibles, art, and virtual real estate.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/nft"/>
public class NftApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "nfts";

    /// <summary>
    /// Get the transfer NFT history for an account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountNftHistoryRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the NFT events history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getAccountNftHistory"/>
    public Task<AccountEvents> AccountHistory(
        AccountNftHistoryRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return RestClient.GetJsonAsync<AccountEvents>(
            $"accounts/{request.Address.ToFriendlyString()}/nfts/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// Get NFT collections.
    /// </summary>
    /// <param name="request"><inheritdoc cref="NftCollectionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of NFT collections.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftCollections"/>
    public async Task<IReadOnlyList<TonApiNftCollection>> Collections(
        NftCollectionsRequest request = default,
        CancellationToken cancellationToken = default
    )
    {
        NftCollections response = await GetJsonAsync<NftCollections>(
            "collections",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get NFT collection by collection address.
    /// </summary>
    /// <param name="address">The NFT collection address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of NFT collection.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftCollection"/>
    public Task<TonApiNftCollection> Collection(IAddress address, CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiNftCollection>($"collections/{address.ToFriendlyString()}", cancellationToken: cancellationToken);

    /// <summary>
    /// Get NFT collection by their addresses.
    /// </summary>
    /// <param name="addresses">The list of NFT collection addresses.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of NFT collections.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftCollectionItemsByAddresses"/>
    public async Task<IReadOnlyList<TonApiNftCollection>> CollectionByAddresses(
        IEnumerable<IAddress> addresses,
        CancellationToken cancellationToken = default
    )
    {
        NftCollections response = await PostJsonAsync<NftCollections>(
            "collections/_bulk",
            data: new AccountIds { List = addresses },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get NFT items from collection by collection address.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ItemsFromCollectionRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of NFT collection items.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getItemsFromCollection"/>
    public async Task<IReadOnlyList<TonApiNftItem>> ItemsFromCollection(
        ItemsFromCollectionRequest request,
        CancellationToken cancellationToken = default
    )
    {
        NftItems response = await GetJsonAsync<NftItems>(
            $"collections/{request.Address.ToFriendlyString()}/items",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get NFT items by their addresses.
    /// </summary>
    /// <param name="addresses">The list of NFT item addresses.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the NFT items.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftItemsByAddresses"/>
    public async Task<IReadOnlyList<TonApiNftItem>> ItemsByAddresses(
        IEnumerable<IAddress> addresses,
        CancellationToken cancellationToken = default
    )
    {
        NftItems response = await PostJsonAsync<NftItems>(
            "_bulk",
            data: new AccountIds { List = addresses },
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get NFT item by its address.
    /// </summary>
    /// <param name="address">The NFT item address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the NFT item.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftItemByAddress"/>
    public Task<TonApiNftItem> ItemByAddress(IAddress address, CancellationToken cancellationToken = default)
        => GetJsonAsync<TonApiNftItem>(address.ToFriendlyString(), cancellationToken: cancellationToken);

    /// <summary>
    /// Get the transfer NFTs history for account.
    /// </summary>
    /// <param name="request"><inheritdoc cref="NftHistoryByIdRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the NFT events history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-NFT-getNftHistoryByID"/>
    public Task<AccountEvents> HistoryById(
        NftHistoryByIdRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"{request.Address.ToFriendlyString()}/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }
}
namespace NTon.TonClient.TonConsole.V2;

/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/storage"/>
public class StorageApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "storage";

    /// <summary>
    /// Get TON storage providers deployed to the blockchain.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the	list of storage providers.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Storage-getStorageProviders"/>
    public async Task<IReadOnlyList<StorageProvider>> Providers(CancellationToken cancellationToken = default)
    {
        StorageProviders response = await GetJsonAsync<StorageProviders>(
            "providers",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }
}
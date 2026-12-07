namespace NTon.TonClient.TonConsole.V2;

/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/utilities"/>
public class UtilitiesApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "";

    /// <summary>
    /// Get the openapi.json file.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the openapi.json file stream.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Utilities-getOpenapiJson"/>
    public Task<Stream> OpenapiJson(CancellationToken cancellationToken = default)
        => RestClient.GetStreamAsync("openapi.json", cancellationToken: cancellationToken);

    /// <summary>
    /// Get the openapi.yml file.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the openapi.yml file stream.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Utilities-getOpenapiYml"/>
    public Task<Stream> OpenapiYml(CancellationToken cancellationToken = default)
        => RestClient.GetStreamAsync("openapi.yml", cancellationToken: cancellationToken);

    /// <summary>
    /// Get the TON API service status.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the TON API service status.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Utilities-status"/>
    public Task<ServiceStatus> Status(CancellationToken cancellationToken = default)
        => RestClient.GetJsonAsync<ServiceStatus>("status", cancellationToken: cancellationToken);

    /// <summary>
    /// Parse address and display in all formats.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the all forms and info of the address.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Utilities-addressParse"/>
    public Task<AddressInfo> AddressParse(Address address, CancellationToken cancellationToken = default)
    {
        return RestClient.GetJsonAsync<AddressInfo>(
            $"address/{address.ToFriendlyString()}/parse",
            cancellationToken: cancellationToken
        );
    }
}
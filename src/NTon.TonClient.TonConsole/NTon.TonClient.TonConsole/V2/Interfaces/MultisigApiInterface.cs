namespace NTon.TonClient.TonConsole.V2;

/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/multisig"/>
public class MultisigApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "multisig";

    /// <summary>
    /// Get multisig account info.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the multisig account.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Multisig-getMultisigAccount"/>
    public Task<Multisig> MultisigAccount(Address address, CancellationToken cancellationToken = default)
        => GetJsonAsync<Multisig>(address.ToFriendlyString(), cancellationToken: cancellationToken);
}
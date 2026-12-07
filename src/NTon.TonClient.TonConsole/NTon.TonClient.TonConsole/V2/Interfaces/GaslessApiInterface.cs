namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Gasless transactions on the TON platform enable users to send transactions without paying gas fees directly from their wallets.
/// This is achieved using Signed Internal Messages sent through a gas proxy contract, which covers the transaction fees on behalf of the user.
/// This approach simplifies blockchain interactions, making it easier for users who may not have TON tokens in their wallets.
/// This service only works with <see href="https://github.com/tonkeeper/w5/blob/main/Specification.md">W5 wallets</see>.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/gasless"/>
public class GaslessApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "gasless";

    /// <summary>
    /// Returns configuration of gasless transfers.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the gasless config.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Gasless-gaslessConfig"/>
    public Task<GaslessConfig> Config(CancellationToken cancellationToken = default)
        => GetJsonAsync<GaslessConfig>("config", cancellationToken: cancellationToken);

    /// <summary>
    /// Estimates the cost of the given messages and returns a payload to sign.
    /// </summary>
    /// <param name="request"><inheritdoc cref="GaslessEstimateRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the payload to sign.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Gasless-gaslessEstimate"/>
    public Task<SignRawParams> Estimate(
        GaslessEstimateRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<SignRawParams>(
            $"estimate/{request.MasterId.ToFriendlyString()}",
            new GaslessInternalMessages(request),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Submits the signed gasless transaction message to the network.
    /// </summary>
    /// <param name="request"><inheritdoc cref="GaslessSend" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Gasless-gaslessSend"/>
    public Task Send(GaslessSend request, CancellationToken cancellationToken = default)
        => PostAsync("send", request, cancellationToken: cancellationToken);
}
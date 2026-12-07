namespace NTon.TonClient.TonConsole.V2;

/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/inscriptions"/>
/// <param name="restClient">The REST API client.</param>
public class InscriptionsApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "experimental";

    /// <summary>
    /// <para>Get all inscriptions by owner address.</para>
    /// <para>It's experimental API and can be dropped in the future.</para>
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountInscriptionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account inscriptions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Inscriptions-getAccountInscriptions"/>
    public async Task<IReadOnlyList<InscriptionBalance>> AccountInscriptions(
        AccountInscriptionsRequest request,
        CancellationToken cancellationToken = default
    )
    {
        InscriptionBalances response = await GetJsonAsync<InscriptionBalances>(
            request.GetData().ToUrlParams($"accounts/{request.Address.ToFriendlyString()}/inscriptions"),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// <para>Get the transfer inscriptions history for account.</para>
    /// <para>It's experimental API and can be dropped in the future.</para>
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountInscriptionsHistoryRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Inscriptions-getAccountInscriptionsHistory"/>
    public Task<AccountEvents> AccountInscriptionsHistory(
        AccountInscriptionsHistoryRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"accounts/{request.Address.ToFriendlyString()}/inscriptions/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// <para>Get the transfer inscriptions history for account.</para>
    /// <para>It's experimental API and can be dropped in the future.</para>
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountInscriptionsHistoryByTickerRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Inscriptions-getAccountInscriptionsHistoryByTicker"/>
    public Task<AccountEvents> AccountInscriptionsHistoryByTicker(
        AccountInscriptionsHistoryByTickerRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<AccountEvents>(
            $"accounts/{request.Address.ToFriendlyString()}/inscriptions/{request.Ticker.HttpEscape()}/history",
            request.GetData(),
            request.GetHeaders(),
            cancellationToken
        );
    }

    /// <summary>
    /// <para>Return comment for making operation with inscription.</para>
    /// <para>Please don't use it if you don't know what you are doing.</para>
    /// </summary>
    /// <param name="request"><inheritdoc cref="InscriptionOpTemplateRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Inscriptions-getInscriptionOpTemplate"/>
    public Task<InscriptionOpTemplate> InscriptionOpTemplate(
        InscriptionOpTemplateRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<InscriptionOpTemplate>(
            "inscriptions/op-template",
            request.GetData(),
            cancellationToken: cancellationToken
        );
    }
}
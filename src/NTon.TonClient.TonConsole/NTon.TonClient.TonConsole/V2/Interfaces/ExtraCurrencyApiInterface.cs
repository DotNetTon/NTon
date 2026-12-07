namespace NTon.TonClient.TonConsole.V2;

/// <param name="restClient">The REST API client.</param>
public class ExtraCurrencyApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "extra-currency";

    /// <summary>
    /// Get extra currency info by ID.
    /// </summary>
    /// <param name="extraCurrencyId">The extra currency ID.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the extra currency info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-ExtraCurrency-getExtraCurrencyInfo"/>
    public Task<EcPreview> Info(int extraCurrencyId, CancellationToken cancellationToken = default)
        => GetJsonAsync<EcPreview>(extraCurrencyId.ToString(), cancellationToken: cancellationToken);
}
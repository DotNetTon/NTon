namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Rates service provides access to exchange rates for various tokens on the TON blockchain.
/// This service calculates token prices using data from our indexer and liquidity pools such as Stonfi and Dedust,
/// offering a comprehensive view of verified tokens, their reserves, and holder counts.
/// <para><u>The rates provided are for informational purposes only. Do not use this data for financial transactions.</u></para>
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/rates"/>
public class RatesApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "rates";

    /// <summary>
    /// Get the token price in the chosen currency for display only.
    /// </summary>
    /// <param name="request"><inheritdoc cref="RatesRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the tokens rates.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Rates-getRates"/>
    public async Task<IReadOnlyDictionary<string, TokenRates>> Rates(
        RatesRequest request,
        CancellationToken cancellationToken = default
    )
    {
        TokenRatesWrapper response = await RestClient.GetJsonAsync<TokenRatesWrapper>(
            request.GetData().ToUrlParams(Folder),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get chart by token.
    /// </summary>
    /// <param name="request"><inheritdoc cref="ChartRatesRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the token chart.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Rates-getChartRates"/>
    public async Task<IReadOnlyList<ChartPoint>> ChartRates(
        ChartRatesRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ChartPoints response = await GetJsonAsync<ChartPoints>(
            "chart",
            request.GetData(),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get the TON price from markets.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the markets rates.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Rates-getMarketsRates"/>
    public async Task<IReadOnlyList<MarketTonRates>> MarketsRates(CancellationToken cancellationToken = default)
    {
        Markets response = await GetJsonAsync<Markets>(
            "markets",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }
}
namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="InscriptionsApiInterface.AccountInscriptionsHistoryByTicker"/>.
/// </summary>
public readonly record struct AccountInscriptionsHistoryByTickerRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }
    public string Ticker { get; init; }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }

    /// <summary>
    /// Omit this parameter to get last events.
    /// </summary>
    public ulong? BeforeLt { get; init; }
    public uint? Limit { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2);

        if (BeforeLt.HasValue)
            data.Add("before_lt", BeforeLt.Value.ToString());

        if (Limit.HasValue)
            data.Add("limit", Limit.Value.ToString());

        return data;
    }
    public Dictionary<string, string>? GetHeaders()
    {
        Dictionary<string, string>? headers = null;

        if (!string.IsNullOrEmpty(AcceptLanguage))
            headers = new() { { HttpExtensions.HeaderAcceptLanguage, AcceptLanguage } };

        return headers;
    }
}
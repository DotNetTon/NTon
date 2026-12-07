namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="StakingApiInterface.Pools"/>.
/// </summary>
public readonly record struct StakingPoolsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress? AvailableFor { get; init; }

    /// <summary>
    /// Return also pools not from white list - just compatible by interfaces (maybe dangerous!).
    /// </summary>
    public bool? IncludeUnverified { get; init; }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2);

        if (AvailableFor is not null)
            data.Add("available_for", AvailableFor.ToFriendlyString());

        if (IncludeUnverified.HasValue)
            data.Add("include_unverified", IncludeUnverified.Value.ToHttpString());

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
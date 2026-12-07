namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="RatesApiInterface.Rates"/>.
/// </summary>
public readonly record struct RatesRequest
{
    /// <summary>
    /// Accept ton and Jetton master addresses.
    /// </summary>
    public IEnumerable<string> Tokens { get; init; }

    /// <summary>
    /// Accept ton and all possible fiat currencies.
    /// </summary>
    public IEnumerable<string> Currencies { get; init; }
    public UriQueryParams GetData()
    {
        return
        [
            new("tokens", Tokens.ToHttpString()),
            new("currencies", Currencies.ToHttpString())
        ];
    }
}
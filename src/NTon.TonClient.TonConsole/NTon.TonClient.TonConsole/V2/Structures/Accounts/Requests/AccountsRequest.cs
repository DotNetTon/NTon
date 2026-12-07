namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.Accounts"/>.
/// </summary>
public readonly record struct AccountsRequest
{
    /// <summary>
    /// The list of account addresses.
    /// </summary>
    public IEnumerable<IAddress> Addresses { get; init; }

    /// <summary>
    /// The name of the currency, e.g. USD.
    /// </summary>
    public string? Currency { get; init; }
    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (!string.IsNullOrEmpty(Currency))
            data = [new("currency", Currency)];

        return data;
    }
}
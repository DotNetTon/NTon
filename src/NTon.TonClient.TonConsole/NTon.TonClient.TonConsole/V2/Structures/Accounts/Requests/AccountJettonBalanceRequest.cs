namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.JettonBalance"/>.
/// </summary>
public readonly record struct AccountJettonBalanceRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The Jetton master address.
    /// </summary>
    public IAddress JettonAddress { get; init; }

    /// <summary>
    /// Accept TON and all possible fiat currencies.
    /// </summary>
    public IEnumerable<string>? Currencies { get; init; }

    /// <summary>
    /// List supported extensions.
    /// </summary>
    public IEnumerable<string>? SupportedExtensions { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2);

        if (Currencies != null)
            data.Add("currencies", Currencies.ToHttpString());

        if (SupportedExtensions != null)
            data.Add("supported_extensions", SupportedExtensions.ToHttpString());

        return data;
    }
}
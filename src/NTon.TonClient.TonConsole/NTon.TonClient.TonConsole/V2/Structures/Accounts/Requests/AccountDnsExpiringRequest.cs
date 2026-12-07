namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.DnsExpiring"/>.
/// </summary>
public readonly record struct AccountDnsExpiringRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The number of days before expiration.
    /// </summary>
    public uint? Period { get; init; }
    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (Period.HasValue)
            data = [new("period", Period.Value.ToString())];

        return data;
    }
}
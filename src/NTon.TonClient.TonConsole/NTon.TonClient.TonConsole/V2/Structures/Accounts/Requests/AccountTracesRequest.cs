namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.Traces"/>.
/// </summary>
public readonly record struct AccountTracesRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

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
}
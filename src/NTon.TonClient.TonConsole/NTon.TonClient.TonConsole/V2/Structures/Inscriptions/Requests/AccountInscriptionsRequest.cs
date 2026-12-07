namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="InscriptionsApiInterface.AccountInscriptions"/>.
/// </summary>
public readonly record struct AccountInscriptionsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }
    public uint? Limit { get; init; }
    public uint? Offset { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2);

        if (Limit.HasValue)
            data.Add("limit", Limit.Value.ToString());

        if (Offset.HasValue)
            data.Add("offset", Offset.Value.ToString());

        return data;
    }
}
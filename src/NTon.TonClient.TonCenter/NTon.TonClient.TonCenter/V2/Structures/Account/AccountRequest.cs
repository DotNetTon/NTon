namespace NTon.TonClient.TonCenter.V2;

/// <summary>
/// Request params to retrieve account information.
/// </summary>
public readonly struct AccountRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public required IAddress Address { get; init; }

    /// <summary>
    /// Seqno of a masterchain block.
    /// If not specified, latest blockchain state will be used.
    /// </summary>
    public int? SeqNo { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2)
        {
            { "address", Address.ToFriendlyString() }
        };

        if (SeqNo.HasValue)
            data.Add("seqno", SeqNo.Value.ToString());

        return data;
    }
}
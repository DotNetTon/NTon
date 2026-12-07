namespace NTon.TonClient.TonCenter.V2;

/// <summary>
/// Request params to retrieve blockchain configuration parameter.
/// </summary>
public readonly record struct GetConfigParamRequest
{
    /// <summary>
    /// The config parameter number.
    /// </summary>
    public required int ConfigId { get; init; }

    /// <summary>
    /// Seqno of a masterchain block.
    /// If not specified, latest blockchain state will be used.
    /// </summary>
    public uint? SeqNo { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(2)
        {
            { "config_id", ConfigId.ToString() }
        };

        if (SeqNo.HasValue)
            data.Add("seqno", SeqNo.Value.ToString());

        return data;
    }
}
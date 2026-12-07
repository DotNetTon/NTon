namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.NftItems"/>.
/// </summary>
public readonly record struct AccountNftItemsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The NFT collection address.
    /// </summary>
    public IAddress? Collection { get; init; }
    public uint? Limit { get; init; }
    public uint? Offset { get; init; }

    /// <summary>
    /// Selling NFT items in TON implemented usually via transfer items to special selling account.
    /// This option enables including items which owned not directly.
    /// </summary>
    public bool? IndirectOwnership { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(4);

        if (Collection != null)
            data.Add("collection", Collection.ToFriendlyString());

        if (Limit.HasValue)
            data.Add("limit", Limit.Value.ToString());

        if (Offset.HasValue)
            data.Add("offset", Offset.Value.ToString());

        if (IndirectOwnership.HasValue)
            data.Add("indirect_ownership", IndirectOwnership.Value.ToHttpString());

        return data;
    }
}
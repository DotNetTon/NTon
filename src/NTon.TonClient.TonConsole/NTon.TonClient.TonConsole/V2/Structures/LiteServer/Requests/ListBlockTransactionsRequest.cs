using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.ListBlockTransactions"/>.
/// </summary>
public readonly record struct ListBlockTransactionsRequest
{
    /// <summary>
    /// The block ID.
    /// </summary>
    public IBlockIdExt BlockId { get; init; }
    public ListBlockTransactionsMode Mode { get; init; }
    public uint Count { get; init; }

    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress? Address { get; init; }
    public ulong? Lt { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new()
        {
            { "mode", ((uint)Mode).ToString() },
            { "count", Count.ToString() }
        };

        if (Address is not null)
            data.Add("account_id", Address.ToFriendlyString());

        if (Lt.HasValue)
            data.Add("lt", Lt.Value.ToString());

        return data;
    }
}
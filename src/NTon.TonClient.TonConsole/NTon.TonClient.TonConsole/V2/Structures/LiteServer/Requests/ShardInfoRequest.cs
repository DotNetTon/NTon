using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.ShardInfo"/>.
/// </summary>
public readonly record struct ShardInfoRequest
{
    /// <summary>
    /// The block ID.
    /// </summary>
    public IBlockIdExt BlockId { get; init; }
    public Workchain Workchain { get; init; }
    public long Shard { get; init; }
    public bool Exact { get; init; }
    public UriQueryParams GetData()
    {
        return new UriQueryParams(3)
        {
            { "workchain", ((int)Workchain).ToString() },
            { "shard", Shard.ToHex() },
            { "exact", Exact.ToHttpString() }
        };
    }
}
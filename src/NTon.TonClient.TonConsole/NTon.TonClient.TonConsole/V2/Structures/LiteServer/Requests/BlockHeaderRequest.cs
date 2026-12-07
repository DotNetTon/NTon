using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.BlockHeader"/>.
/// </summary>
public readonly record struct BlockHeaderRequest
{
    /// <summary>
    /// The block ID.
    /// </summary>
    public IBlockIdExt BlockId { get; init; }
    public BlockHeaderMode Mode { get; init; }
    public UriQueryParams GetData()
    {
        return new UriQueryParams(1)
        {
            { "mode", ((uint)Mode).ToString() }
        };
    }
}
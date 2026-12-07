using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.BlockProof"/>.
/// </summary>
public readonly record struct BlockProofRequest
{
    /// <summary>
    /// The known block ID.
    /// </summary>
    public IBlockIdExt KnownBlock { get; init; }

    /// <summary>
    /// The target block ID.
    /// </summary>
    public IBlockIdExt? TargetBlock { get; init; }
    public BlockProofMode Mode { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new()
        {
            { "known_block", KnownBlock.ToApiId() },
            { "mode", ((uint)Mode).ToString() }
        };

        if (TargetBlock is not null)
            data.Add("target_block", TargetBlock.ToApiId());

        return data;
    }
}
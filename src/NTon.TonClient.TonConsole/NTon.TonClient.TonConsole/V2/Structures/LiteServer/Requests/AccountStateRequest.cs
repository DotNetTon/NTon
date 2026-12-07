using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.AccountState"/>.
/// </summary>
public readonly record struct AccountStateRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The target block.
    /// </summary>
    public IBlockIdExt? TargetBlock { get; init; }
    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (TargetBlock is not null)
            data = [new("target_block", TargetBlock.ToApiId())];

        return data;
    }
}
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Exposes a masterchain information.
/// </summary>
public interface IMasterchainInfo
{
    TonNodeBlockIdExt Last { get; }
    Hash StateRootHash { get; }
    ZeroStateIdExt Init { get; }
}
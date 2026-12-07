using System.Text.Json.Serialization;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

/// <summary>
/// A masterchain info.
/// </summary>
public readonly record struct TonCenterMasterchainInfo
{
    [JsonPropertyName("last")]
    public TonNodeBlockIdExt Last { get; init; }

    [JsonPropertyName("state_root_hash")]
    public Hash StateRootHash { get; init; }

    [JsonPropertyName("init")]
    public ZeroStateIdExt Init { get; init; }
}
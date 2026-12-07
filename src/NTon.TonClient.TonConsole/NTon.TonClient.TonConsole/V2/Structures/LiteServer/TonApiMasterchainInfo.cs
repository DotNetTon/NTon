using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A masterchain info.
/// </summary>
public readonly record struct TonApiMasterchainInfo
{
    [JsonPropertyName("last")]
    public TonApiBlockIdExt Last { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("state_root_hash")]
    public Hash StateRootHash { get; init; }

    [JsonPropertyName("init")]
    public TonApiZeroStateIdExt Init { get; init; }
}
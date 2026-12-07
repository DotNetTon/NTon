using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A masterchain info ext.
/// </summary>
public readonly record struct TonApiMasterchainInfoExt
{
    [JsonPropertyName("mode")]
    public MasterchainInfoExtMode Mode { get; init; }

    [JsonPropertyName("version")]
    public int Version { get; init; }

    [JsonPropertyName("capabilities")]
    public long Capabilities { get; init; }

    [JsonPropertyName("last")]
    public TonApiBlockIdExt Last { get; init; }

    [JsonPropertyName("last_utime")]
    public int LastUtime { get; init; }

    [JsonPropertyName("now")]
    public int Now { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("state_root_hash")]
    public Hash StateRootHash { get; init; }

    [JsonPropertyName("init")]
    public TonApiZeroStateIdExt Init { get; init; }
}
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.V2;

internal readonly struct ConsensusBlock
{
    [JsonPropertyName("consensus_block")]
    public uint SeqNo { get; init; }

    [JsonPropertyName("timestamp")]
    public uint Timestamp { get; init; }
}
using System.Text.Json.Serialization;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

public readonly struct TonCenterBlockSignatures
{
    [JsonPropertyName("id")]
    public TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("signatures")]
    public IReadOnlyList<TonCenterBlockSignature> Signatures { get; init; }

    [JsonPropertyName("session_id")]
    public Hash? SessionId { get; init; }

    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    [JsonPropertyName("candidate")]
    public ByteArray Candidate { get; init; }
}
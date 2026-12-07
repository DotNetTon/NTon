using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;

namespace NTon.TonClient.TonCenter.V2;

public readonly struct TonCenterBlockSignature
{
    [JsonPropertyName("node_id_short")]
    public Hash NodeIdShort { get; init; }

    [JsonPropertyName("signature")]
    public Ed25519Signature Signature { get; init; }
}
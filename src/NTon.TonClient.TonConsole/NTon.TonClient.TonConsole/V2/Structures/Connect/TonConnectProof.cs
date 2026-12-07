using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Data that is expected from TON Connect.
/// </summary>
/// <remarks>Schema name: #/components/schemas/TonConnectProof</remarks>
public readonly record struct TonConnectProof
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("proof")]
    public ProofData Proof { get; init; }
    public readonly record struct ProofData
    {
        [JsonPropertyName("domain")]
        public Domain Domain { get; init; }

        [JsonPropertyName("payload")]
        public ByteArray Payload { get; init; }

        [JsonPropertyName("signature")]
        public Ed25519Signature Signature { get; init; }

        [JsonPropertyName("state_init")]
        public ByteArray StateInit { get; init; }

        [JsonPropertyName("timestamp")]
        public uint Timestamp { get; init; }
    }
    public readonly record struct Domain
    {
        [JsonPropertyName("length_bytes")]
        public int LengthBytes { get; init; }

        [JsonPropertyName("value")]
        public string Value { get; init; }
    }
}
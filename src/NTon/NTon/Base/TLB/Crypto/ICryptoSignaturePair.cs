using System.Text.Json.Serialization;
using NTon.Crypto.Ed25519;

namespace NTon.Base.TLB.Crypto;

/// <summary>
/// Exposes a cryptographic signature object containing the signer's identity and his signature.
/// </summary>
public interface ICryptoSignaturePair
{
    /// <summary>
    /// The short ID (hash of a public key) of an ADNL node of a signer.
    /// </summary>
    [JsonPropertyName("node_id_short")]
    Hash NodeIdShort { get; }

    /// <summary>
    /// The ED25519 signature.
    /// </summary>
    [JsonPropertyName("signature")]
    Ed25519Signature Signature { get; }
}
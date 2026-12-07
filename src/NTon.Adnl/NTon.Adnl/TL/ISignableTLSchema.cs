using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.TL;

/// <summary>
/// Exposes a signable TL schema.
/// </summary>
public interface ISignableTLSchema : ITLSchema
{
    /// <summary>
    /// The public key of the signer.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonPropertyOrder(int.MinValue + 1)]
    IPublicKey Id { get; }

    /// <summary>
    /// The signature of this schema.
    /// </summary>
    [JsonPropertyName("signature")]
    [JsonPropertyOrder(int.MinValue)]
    Ed25519Signature Signature { get; }

    /// <summary>
    /// Signs this TL schema with a specified key pair.
    /// </summary>
    /// <inheritdoc cref="SignableTLSchema{TSelf}.Sign(Ed25519KeyPair, SignableTLSchema{TSelf})"/>
    void Sign(Ed25519KeyPair keyPair);

    /// <summary>
    /// Verifies a signature of this TL schema using the public key from its property <see cref="Id"/>.
    /// </summary>
    /// <inheritdoc cref="SignableTLSchema{TSelf}.VerifySign(ReadOnlySpan{byte}, SignableTLSchema{TSelf})"/>
    bool VerifySign();
}
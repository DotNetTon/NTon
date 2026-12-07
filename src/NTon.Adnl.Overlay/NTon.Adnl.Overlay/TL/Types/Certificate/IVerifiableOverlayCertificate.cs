using System.Text.Json.Serialization;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Exposes a verifiable overlay certificate for shard nodes that grants (by validator)
/// permissions to create and send overlay broadcasts.
/// </summary>
public interface IVerifiableOverlayCertificate : IOverlayCertificate
{
    /// <summary>
    /// <para>The issuer's public key.</para>
    /// <para>It's a validator's public key (not an ANDL node ID).</para>
    /// </summary>
    [JsonPropertyName("issued_by")]
    IPublicKey IssuedBy { get; }

    /// <summary>
    /// The date of the expiration of the certificate.
    /// </summary>
    [JsonPropertyName("expire_at")]
    int ExpireAt { get; }

    /// <summary>
    /// The maximum data size that can be sent via overlay broadcasts.
    /// </summary>
    [JsonPropertyName("max_size")]
    int MaxSize { get; }

    /// <summary>
    /// The certificate flags.
    /// </summary>
    [JsonPropertyName("flags")]
    OverlayCertificateFlag Flags { get; }

    /// <summary>
    /// The issuer's signature.
    /// </summary>
    [JsonPropertyName("signature")]
    Ed25519Signature Signature { get; }

    /// <summary>
    /// Verifies that this certificate is issued for the specified public key.
    /// </summary>
    /// <param name="overlayId">The overlay ID.</param>
    /// <param name="publicKey">The public key.</param>
    /// <returns><see cref="bool">true</see> if this certificate is issued for the specified public key; otherwise <see cref="bool">false</see>.</returns>
    /// <inheritdoc cref="SignableTLSchema{TSelf}.VerifySign()" path="/exception"/>
    bool VerifyIssuedPublicKey(PubOverlay overlayId, IPublicKey publicKey);
}
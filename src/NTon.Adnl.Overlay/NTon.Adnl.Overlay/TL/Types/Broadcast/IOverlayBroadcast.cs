using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Exposes an overlay broadcast.
/// </summary>
public interface IOverlayBroadcast : ITLSchema
{
    /// <summary>
    /// The number of seconds of the window for receiving incoming broadcasts.
    /// </summary>
    public const int AcceptWindow = 20;

    /// <summary>
    /// <para>The public key of the source (not an ADNL node ID) of the data.</para>
    /// <para>It's shard's public key (not an ANDL node ID).</para>
    /// </summary>
    /// <remarks>
    /// Unique key of the broadcast ID.
    /// </remarks>
    IPublicKey Source { get; }

    /// <inheritdoc cref="IOverlayCertificate"/>
    IOverlayCertificate Certificate { get; }

    /// <summary>
    /// The broadcast flags.
    /// </summary>
    /// <remarks>
    /// Unique key of the broadcast ID.
    /// </remarks>
    BroadcastFlag Flags { get; }

    /// <summary>
    /// The data that transmitted via broadcast.
    /// </summary>
    /// <remarks>
    /// Unique key of the broadcast ID.
    /// </remarks>
    ByteArray Data { get; }

    /// <summary>
    /// The date (UTC) of creating the broadcast transmission.
    /// </summary>
    int Date { get; }

    /// <summary>
    /// The source's signature of the data that was transmitted via this broadcast.
    /// </summary>
    Ed25519Signature Signature { get; }

    /// <summary>
    /// Indicates that the broadcast is FEC.
    /// </summary>
    bool IsFec { get; }

    /// <summary>
    /// Indicates that the broadcast is either outdated or too recent.
    /// </summary>
    bool IsOutdated { get; }

    /// <summary>
    /// Indicates that the broadcast has flag <see cref="BroadcastFlag.AnySender"/>.
    /// </summary>
    bool AnySenderAllowed { get; }

    /// <summary>
    /// Computes the broadcast ID hash.
    /// </summary>
    /// <returns>The hash of the broadcast ID.</returns>
    Hash GetBroadcastIdHash();

    /// <summary>
    /// Checks the broadcast certificate and the broadcast's compliance with this certificate.
    /// </summary>
    /// <remarks>
    /// The certificate issuer will not be verified.
    /// </remarks>
    /// <param name="overlayId">The ID of the overlay in which the broadcast was received.</param>
    /// <returns>The check result.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <inheritdoc cref="IVerifiableOverlayCertificate.VerifyIssuedPublicKey(PubOverlay, IPublicKey)" path="/exception"/>
    BroadcastCheckResult CertificateCheck(PubOverlay overlayId);

    /// <inheritdoc cref="SignableTLSchema{TSelf}.Sign(Ed25519KeyPair)"/>
    void Sign(Ed25519KeyPair keyPair);

    /// <summary>
    /// Verifies a signature of this TL schema using the public key from its property <see cref="Source"/>.
    /// </summary>
    /// <inheritdoc cref="SignableTLSchema{TSelf}.VerifySign()"/>
    bool VerifySign();

    /// <summary>
    /// Returns the size of the all data that transmitting via Broadcast.
    /// </summary>
    int GetDataSize();

    /// <summary>
    /// Returns the SHA256 hash of the all data that transmitting via Broadcast.
    /// </summary>
    Hash GetDataHash();
}
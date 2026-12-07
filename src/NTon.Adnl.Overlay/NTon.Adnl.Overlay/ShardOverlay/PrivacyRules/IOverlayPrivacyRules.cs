using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay;

/// <summary>
/// Exposes an overlay's privacy rules to check broadcasts.
/// </summary>
public interface IOverlayPrivacyRules
{
    /// <summary>
    /// The maximum data size of an unauthorized broadcast.
    /// </summary>
    int MaxUnauthSize { get; }

    /// <summary>
    /// The default rules of the overlay.
    /// </summary>
    OverlayCertificateFlag Flags { get; }

    /// <summary>
    /// Checks the broadcast for compliance with the overlay's privacy rules.
    /// </summary>
    /// <param name="overlayBroadcast">The overlay broadcast.</param>
    /// <param name="overlayId">The overlay ID.</param>
    /// <returns>The check result.</returns>
    /// <inheritdoc cref="IOverlayBroadcast.CertificateCheck(PubOverlay)" path="/exception"/>
    BroadcastCheckResult CheckBroadcast(IOverlayBroadcast overlayBroadcast, PubOverlay overlayId);

    /// <summary>
    /// Checks the broadcast for compliance with the overlay's authorized sources.
    /// </summary>
    /// <param name="overlayBroadcast">The overlay broadcast.</param>
    /// <param name="publicKeyHash">The public key hash of the source or authorized party of the broadcast.</param>
    /// <returns>The check result.</returns>
    BroadcastCheckResult CheckByAuthorizedKeys(IOverlayBroadcast overlayBroadcast, Hash publicKeyHash);
}
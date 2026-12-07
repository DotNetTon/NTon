using System.Collections.Frozen;
using NTon.Adnl.Overlay.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Overlay;

/// <summary>
/// Represents an overlay's default privacy rules to check broadcasts.
/// </summary>
/// <param name="maxUnauthSize"><inheritdoc cref="IOverlayPrivacyRules.MaxUnauthSize"/></param>
/// <param name="flags"><inheritdoc cref="IOverlayPrivacyRules.Flags"/></param>
/// <param name="authorizedKeys">The list of the authorized keys.</param>
public class OverlayPrivacyRules(
    int maxUnauthSize = BroadcastFec.MaxDataSize,
    OverlayCertificateFlag flags = OverlayCertificateFlag.None,
    IReadOnlyDictionary<Hash, int>? authorizedKeys = null
) : IOverlayPrivacyRules
{
    public static OverlayPrivacyRules Default { get; } = new();
    public int MaxUnauthSize { get; } = maxUnauthSize;
    public OverlayCertificateFlag Flags { get; } = flags;

    private readonly FrozenDictionary<Hash, int> _authorizedKeys
        = authorizedKeys?.ToFrozenDictionary() ?? FrozenDictionary<Hash, int>.Empty;
    public BroadcastCheckResult CheckBroadcast(IOverlayBroadcast overlayBroadcast, PubOverlay overlayId)
    {
        Hash sourceKeyHash = overlayBroadcast.Source.GetHash();
        BroadcastCheckResult sourceCheckResult = CheckByAuthorizedKeys(overlayBroadcast, sourceKeyHash);

        if (
            overlayBroadcast.Certificate is not IVerifiableOverlayCertificate certificate ||
            sourceCheckResult == BroadcastCheckResult.Allowed
        )
        {
            return sourceCheckResult;
        }

        Hash issuerKeyHash = certificate.IssuedBy.GetHash();
        BroadcastCheckResult certificateCheckResult = overlayBroadcast.CertificateCheck(overlayId);
        BroadcastCheckResult issuerCheckResult = CheckByAuthorizedKeys(overlayBroadcast, issuerKeyHash);

        return sourceCheckResult.Max(certificateCheckResult.Min(issuerCheckResult));
    }
    public BroadcastCheckResult CheckByAuthorizedKeys(IOverlayBroadcast overlayBroadcast, Hash publicKeyHash)
    {
        int dataSize = overlayBroadcast.GetDataSize();

        if (!_authorizedKeys.TryGetValue(publicKeyHash, out int maxSize))
        {
            if (dataSize > MaxUnauthSize)
                return BroadcastCheckResult.Forbidden;

            if ((Flags & OverlayCertificateFlag.AllowFec) == 0 && overlayBroadcast.IsFec)
                return BroadcastCheckResult.Forbidden;

            return (Flags & OverlayCertificateFlag.Trusted) != 0
                ? BroadcastCheckResult.Allowed
                : BroadcastCheckResult.NeedCheck;
        }

        return maxSize >= dataSize
            ? BroadcastCheckResult.Allowed
            : BroadcastCheckResult.Forbidden;
    }
}
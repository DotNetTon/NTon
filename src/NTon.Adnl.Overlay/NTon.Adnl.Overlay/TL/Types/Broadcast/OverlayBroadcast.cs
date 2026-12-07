using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.TL;
using Ed25519Core = Org.BouncyCastle.Math.EC.Rfc8032.Ed25519;

namespace NTon.Adnl.Overlay.TL;

public abstract record OverlayBroadcast<TSelf> : TLSchema<TSelf>, IOverlayBroadcast
    where TSelf : TLSchema<TSelf>
{
    public required IPublicKey Source { get; init; }
    public required IOverlayCertificate Certificate { get; init; }
    public BroadcastFlag Flags { get; init; }
    public ByteArray Data { get; init; } = ByteArray.Empty;
    public int Date { get; init; }
    public Ed25519Signature Signature { get => _signature; init => _signature = value; }
    public bool IsOutdated
    {
        get
        {
            int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            return
                Date < now - IOverlayBroadcast.AcceptWindow ||
                Date > now + IOverlayBroadcast.AcceptWindow;
        }
    }
    public bool AnySenderAllowed => (Flags & BroadcastFlag.AnySender) != 0;
    public IPublicKey? Sender { get; set; }
    public abstract bool IsFec { get; }

    private Ed25519Signature _signature = Ed25519Signature.Empty;

    /// <inheritdoc/>
    public OverlayBroadcast() { }

    /// <inheritdoc cref="OverlayBroadcast()"/>
    [SetsRequiredMembers]
    protected OverlayBroadcast(OverlayBroadcast<TSelf> original) : base(original)
    {
        Source = original.Source;
        Certificate = original.Certificate;
        Flags = original.Flags;
        Data = original.Data;
        Date = original.Date;
        _signature = original._signature;
    }

#pragma warning disable IDE0060 // Remove unused parameter
    /// <inheritdoc/>
    public OverlayBroadcast(ref TLReader reader) { }
#pragma warning restore IDE0060 // Remove unused parameter
    public abstract Hash GetBroadcastIdHash();
    public BroadcastCheckResult CertificateCheck(PubOverlay overlayId)
    {
        if (Certificate is not IVerifiableOverlayCertificate certificate)
            throw new InvalidOperationException("The broadcast has empty certificate.");

        if (GetDataSize() > certificate.MaxSize)
            return BroadcastCheckResult.Forbidden;

        int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        if (now > certificate.ExpireAt)
            return BroadcastCheckResult.Forbidden;

        if ((certificate.Flags & OverlayCertificateFlag.AllowFec) == 0 && IsFec)
            return BroadcastCheckResult.Forbidden;

        if (!certificate.VerifyIssuedPublicKey(overlayId, Source))
            return BroadcastCheckResult.Forbidden;

        return (certificate.Flags & OverlayCertificateFlag.Trusted) != 0
            ? BroadcastCheckResult.Allowed
            : BroadcastCheckResult.NeedCheck;
    }

    /// <inheritdoc cref="SignableTLSchema{TSelf}.Sign(Ed25519KeyPair)"/>
    public void Sign(Ed25519KeyPair keyPair)
    {
        Span<byte> buffer = stackalloc byte[BroadcastToSign.PayloadSize];
        TLWriter writer = new(buffer);

        BroadcastToSign.Serialize(this, ref writer);
        _signature = keyPair.Sign(buffer);
    }
    public bool VerifySign()
    {
        if (Source is not PubED25519 pubEd25519)
        {
            throw new Ed25519Exception(
                $"The property '{nameof(Source)}' of a schema '{GetType().Name}' has type {Source.GetType().Name}. " +
                $"Should be assigned by '{nameof(PubED25519)}'."
            );
        }

        return VerifySign(pubEd25519.PublicPoint);
    }
    public bool VerifySign(Ed25519Core.PublicPoint publicKeyPoint)
    {
        Span<byte> buffer = stackalloc byte[BroadcastToSign.PayloadSize];
        TLWriter writer = new(buffer);

        BroadcastToSign.Serialize(this, ref writer);

        return Ed25519KeyPair.VerifySign(publicKeyPoint, buffer, Signature);
    }
    public abstract int GetDataSize();
    public abstract Hash GetDataHash();
}
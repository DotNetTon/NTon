using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

public interface IOverlayCertificateId : ITLSchema
{
    /// <summary>
    /// The <see cref="PubOverlay">overlay ID</see> hash.
    /// </summary>
    Hash OverlayId { get; }

    /// <summary>
    /// The node <see cref="IPublicKey">public key</see> hash.
    /// </summary>
    Hash Node { get; }

    /// <inheritdoc cref="IVerifiableOverlayCertificate.ExpireAt"/>
    int ExpireAt { get; }

    /// <inheritdoc cref="IVerifiableOverlayCertificate.MaxSize"/>
    int MaxSize { get; }
}
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.emptyMemberCertificate = overlay.MemberCertificate")]
public record EmptyMemberCertificate : TLSchema<EmptyMemberCertificate>, IMemberCertificate
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static EmptyMemberCertificate Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}
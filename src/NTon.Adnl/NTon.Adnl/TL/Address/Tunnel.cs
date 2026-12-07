using System.Diagnostics.CodeAnalysis;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.TL;

[TLSchema("adnl.address.tunnel to:int256 pubkey:PublicKey = adnl.Address")]
public record Tunnel : TLSchema<Tunnel>, IAdnlAddress
{
    public Hash To { get; init; } = Hash.Zero;
    public required IPublicKey PublicKey { get; init; }

    /// <inheritdoc/>
    public Tunnel() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Tunnel(ref TLReader reader)
    {
        To = new(ref reader);
        PublicKey = reader.ReadSchema<IPublicKey>();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + To.GetPayloadSize(false) + PublicKey.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(To, false);
        writer.WriteSchema(PublicKey, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Tunnel(ref reader);
}
using System.Diagnostics.CodeAnalysis;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

/// <summary>
/// Represents a structure that defines a data part transmitted via Broadcast.
/// </summary>
[TLSchema("overlay.broadcast " +
    "src:PublicKey " +
    "certificate:overlay.Certificate " +
    "flags:int " +
    "data:bytes " +
    "date:int " +
    "signature:bytes " +
    "= overlay.Broadcast"
)]
public record BroadcastSimple : OverlayBroadcast<BroadcastSimple>, IDeserializableTLSchema
{
    public const int MaxDataSize = 768;
    public override bool IsFec => false;

    private Hash? _dataHash;
    private Hash? _broadcastHash;

    /// <inheritdoc/>
    public BroadcastSimple() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    protected BroadcastSimple(BroadcastSimple original) : base(original) { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BroadcastSimple(ref TLReader reader)
    {
        Source = reader.ReadSchema<IPublicKey>();
        Certificate = reader.ReadSchema<IOverlayCertificate>();
        Flags = (BroadcastFlag)reader.ReadInt32();
        Data = new(ref reader);
        Date = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Source.GetPayloadSize(true) +
            Certificate.GetPayloadSize(true) +
            Data.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, true);
        writer.WriteSchema(Certificate, true);
        writer.Write((int)Flags);
        writer.WriteSchema(Data, false);
        writer.Write(Date);
        writer.WriteSchema(Signature, false);
    }

    /// <remarks>
    /// To calculate ID, it uses the <see cref="BroadcastId"/> structure.
    /// </remarks>
    /// <inheritdoc/>
    public override Hash GetBroadcastIdHash()
    {
        Hash? id = _broadcastHash;

        if (id is null)
        {
            id = BroadcastId.GetHash(this);
            _broadcastHash = id;
        }

        return id;
    }
    public override int GetDataSize() => Data.Length;
    public override Hash GetDataHash()
    {
        Hash? id = _dataHash;

        if (id is null)
        {
            id = Hash.FromSha256Hash(Data.Span);
            _dataHash = id;
        }

        return id;
    }
    public virtual bool Equals(BroadcastSimple? other)
    {
        if (other is null)
            return false;

        return ReferenceEquals(this, other) || base.Equals(other);
    }
    public override int GetHashCode() => base.GetHashCode();
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastSimple(ref reader);
}
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.broadcast.toSign hash:int256 date:int = overlay.broadcast.ToSign")]
public record BroadcastToSign :
    HashableTLSchema<BroadcastToSign, IOverlayBroadcast>,
    ISlimSerializableTLSchema<BroadcastToSign, IOverlayBroadcast>,
    IDeserializableTLSchema
{
    public static int PayloadSize => 40;
    public Hash Hash { get; init; } = Hash.Zero;
    public int Date { get; init; }

    /// <inheritdoc/>
    public BroadcastToSign() { }

    /// <inheritdoc/>
    public BroadcastToSign(IOverlayBroadcast broadcast)
    {
        Hash = broadcast.GetBroadcastIdHash();
        Date = broadcast.Date;
    }

    /// <inheritdoc/>
    public BroadcastToSign(ref TLReader reader)
    {
        Hash = new(ref reader);
        Date = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
        writer.Write(Date);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BroadcastToSign(ref reader);
    public static void Serialize(IOverlayBroadcast broadcast, ref TLWriter writer)
    {
        writer.Write(OpCode);
        writer.WriteSchema(broadcast.GetBroadcastIdHash(), false);
        writer.Write(broadcast.Date);
    }
}
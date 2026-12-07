using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp2.complete transfer_id:int256 part:int = rldp2.MessagePart")]
public record RldpCompleteV2 : TLSchema<RldpCompleteV2>, IRldpComplete
{
    public Hash TransferId { get; init; } = Hash.Zero;
    public int Part { get; init; }

    /// <inheritdoc/>
    public RldpCompleteV2() { }

    /// <inheritdoc/>
    public RldpCompleteV2(ref TLReader reader)
    {
        TransferId = new(ref reader);
        Part = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TransferId.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(TransferId, false);
        writer.Write(Part);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpCompleteV2(ref reader);
}
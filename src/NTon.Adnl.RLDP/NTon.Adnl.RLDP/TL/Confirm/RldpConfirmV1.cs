using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp.confirm transfer_id:int256 part:int seqno:int = rldp.MessagePart")]
public record RldpConfirmV1 : TLSchema<RldpConfirmV1>, IRldpConfirm
{
    public Hash TransferId { get; init; } = Hash.Zero;
    public int Part { get; init; }
    public int SeqNo { get; init; }

    /// <inheritdoc/>
    public RldpConfirmV1() { }

    /// <inheritdoc/>
    public RldpConfirmV1(ref TLReader reader)
    {
        TransferId = new(ref reader);
        Part = reader.ReadInt32();
        SeqNo = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TransferId.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(TransferId, false);
        writer.Write(Part);
        writer.Write(SeqNo);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpConfirmV1(ref reader);
}
using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp2.confirm " +
    "transfer_id:int256 " +
    "part:int " +
    "max_seqno:int " +
    "received_mask:int " +
    "received_count:int " +
    "= rldp2.MessagePart"
)]
public record RldpConfirmV2 : TLSchema<RldpConfirmV2>, IRldpConfirm
{
    public Hash TransferId { get; init; } = Hash.Zero;
    public int Part { get; init; }
    public int SeqNo { get; init; }
    public int ReceivedMask { get; init; }
    public int ReceivedCount { get; init; }

    /// <inheritdoc/>
    public RldpConfirmV2() { }

    /// <inheritdoc/>
    public RldpConfirmV2(ref TLReader reader)
    {
        TransferId = new(ref reader);
        Part = reader.ReadInt32();
        SeqNo = reader.ReadInt32();
        ReceivedMask = reader.ReadInt32();
        ReceivedCount = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TransferId.GetPayloadSize(false) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(TransferId, false);
        writer.Write(Part);
        writer.Write(SeqNo);
        writer.Write(ReceivedMask);
        writer.Write(ReceivedCount);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpConfirmV2(ref reader);
}
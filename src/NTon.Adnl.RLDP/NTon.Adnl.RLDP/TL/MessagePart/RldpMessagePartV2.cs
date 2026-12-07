using System.Diagnostics.CodeAnalysis;
using NTon.FEC.TL;
using NTon.TL;

namespace NTon.Adnl.RLDP.TL;

[TLSchema("rldp2.messagePart " +
    "transfer_id:int256 " +
    "fec_type:fec.Type " +
    "part:int " +
    "total_size:long " +
    "seqno:int " +
    "data:bytes " +
    "= rldp2.MessagePart"
)]
public record RldpMessagePartV2 : TLSchema<RldpMessagePartV2>, IRldpMessagePart
{
    public Hash TransferId { get; init; } = Hash.Zero;
    public required IFecType FecType { get; init; }
    public int Part { get; init; }
    public long TotalSize { get; init; }
    public int SeqNo { get; init; }
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public RldpMessagePartV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RldpMessagePartV2(ref TLReader reader)
    {
        TransferId = new(ref reader);
        FecType = reader.ReadSchema<IFecType>();
        Part = reader.ReadInt32();
        TotalSize = reader.ReadInt64();
        SeqNo = reader.ReadInt32();
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            TransferId.GetPayloadSize(false) +
            FecType.GetPayloadSize(true) +
            Data.GetPayloadSize(false) +
            16;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(TransferId, false);
        writer.WriteSchema(FecType, true);
        writer.Write(Part);
        writer.Write(TotalSize);
        writer.Write(SeqNo);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RldpMessagePartV2(ref reader);
}
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getOutMsgQueueSizes " +
    "mode:# " +
    "wc:mode.0?int " +
    "shard:mode.0?long " +
    "= liteServer.OutMsgQueueSizes"
)]
public record GetOutMsgQueueSizes : TLSchema<GetOutMsgQueueSizes>, ILiteServerRequest<OutMsgQueueSizes>
{
    public OutMsgQueueSizesMode Mode { get; init; }
    public Workchain? Workchain { get; init; }
    public long? Shard { get; init; }

    /// <inheritdoc/>
    public GetOutMsgQueueSizes() { }

    /// <inheritdoc/>
    public GetOutMsgQueueSizes(ref TLReader reader)
    {
        Mode = (OutMsgQueueSizesMode)reader.ReadUInt32();

        if ((Mode & OutMsgQueueSizesMode.Mode0) != 0)
        {
            Workchain = (Workchain)reader.ReadInt32();
            Shard = reader.ReadInt64();
        }
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            ((Mode & OutMsgQueueSizesMode.Mode0) != 0 ? 12 : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);

        if ((Mode & OutMsgQueueSizesMode.Mode0) != 0)
        {
            if (!Workchain.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Workchain)}.", ref writer);

            if (!Shard.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Shard)}.", ref writer);

            writer.Write((int)Workchain.Value);
            writer.Write(Shard.Value);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetOutMsgQueueSizes(ref reader);
}
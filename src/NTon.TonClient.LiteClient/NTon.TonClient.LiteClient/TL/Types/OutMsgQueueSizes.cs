using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.outMsgQueueSizes " +
    "shards:(vector liteServer.outMsgQueueSize) " +
    "ext_msg_queue_size_limit:int " +
    "= liteServer.OutMsgQueueSizes"
)]
public record OutMsgQueueSizes : TLSchema<OutMsgQueueSizes>, ILiteServerResponse
{
    public required IReadOnlyList<OutMsgQueueSize> Shards { get; init; }
    public int ExtMsgQueueSizeLimit { get; init; }

    /// <inheritdoc/>
    public OutMsgQueueSizes() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutMsgQueueSizes(ref TLReader reader)
    {
        Shards = reader.ReadSchemas<OutMsgQueueSize>().AsReadOnly();
        ExtMsgQueueSizeLimit = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Shards, false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Shards, false);
        writer.Write(ExtMsgQueueSizeLimit);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OutMsgQueueSizes(ref reader);
}
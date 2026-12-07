using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.outMsgQueueSize id:tonNode.blockIdExt size:int = liteServer.OutMsgQueueSize")]
public record OutMsgQueueSize : TLSchema<OutMsgQueueSize>, IDeserializableTLSchema
{
    public required TonNodeBlockIdExt Id { get; init; }
    public int Size { get; init; }

    /// <inheritdoc/>
    public OutMsgQueueSize() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutMsgQueueSize(ref TLReader reader)
    {
        Id = new(ref reader);
        Size = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Size);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OutMsgQueueSize(ref reader);
}
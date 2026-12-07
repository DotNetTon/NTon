using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient;

[TLSchema("liteServer.getBlockOutMsgQueueSize " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "want_proof:mode.0?true " +
    "= liteServer.BlockOutMsgQueueSize"
)]
public record GetBlockOutMsgQueueSize : TLSchema<GetBlockOutMsgQueueSize>, ILiteServerRequest<BlockOutMsgQueueSize>
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public BlockOutMsgQueueSizeMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }

    /// <inheritdoc/>
    public GetBlockOutMsgQueueSize() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetBlockOutMsgQueueSize(ref TLReader reader)
    {
        Mode = (BlockOutMsgQueueSizeMode)reader.ReadUInt32();
        Id = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBlockOutMsgQueueSize(ref reader);
}
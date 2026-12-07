using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.outMsgQueueProof " +
    "queue_proofs:bytes " +
    "block_state_proofs:bytes " +
    "msg_counts:(vector int) " +
    "= tonNode.OutMsgQueueProof"
)]
public record OutMsgQueueProof : TLSchema<OutMsgQueueProof>, IOutMsgQueueProof
{
    [JsonPropertyName("queue_proofs")]
    public ByteArray QueueProofs { get; init; } = ByteArray.Empty;

    [JsonPropertyName("block_state_proofs")]
    public ByteArray BlockStateProofs { get; init; } = ByteArray.Empty;

    [JsonPropertyName("msg_counts")]
    public required IReadOnlyList<int> MsgCounts { get; init; }

    /// <inheritdoc/>
    public OutMsgQueueProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutMsgQueueProof(ref TLReader reader)
    {
        QueueProofs = new(ref reader);
        BlockStateProofs = new(ref reader);

        List<int> counts = new(reader.ReadVectorSize());

        for (int i = 0; i < counts.Capacity; i++)
            counts.Add(reader.ReadInt32());

        MsgCounts = counts.AsReadOnly();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            QueueProofs.GetPayloadSize(false) +
            BlockStateProofs.GetPayloadSize(false) +
            4 +
            4 * MsgCounts.Count;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(BlockStateProofs, false);
        writer.WriteSchema(BlockStateProofs, false);
        writer.Write(MsgCounts.Count);

        for (int i = 0; i < MsgCounts.Count; i++)
            writer.Write(MsgCounts[i]);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new OutMsgQueueProof(ref reader);
}
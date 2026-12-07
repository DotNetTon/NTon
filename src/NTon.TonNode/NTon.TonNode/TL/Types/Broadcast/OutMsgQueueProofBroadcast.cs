using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.outMsgQueueProofBroadcast " +
    "dst_shard:tonNode.shardId " +
    "block:tonNode.blockIdExt " +
    "limits:ImportedMsgQueueLimits " +
    "proof:tonNode.OutMsgQueueProof " +
    "= tonNode.Broadcast"
)]
public record OutMsgQueueProofBroadcast : TLSchema<OutMsgQueueProofBroadcast>, ITonNodeBroadcast
{
    [JsonPropertyName("dst_shard")]
    public required ShardId DestinationShard { get; init; }

    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("limits")]
    public required ImportedMsgQueueLimits Limits { get; init; }

    [JsonPropertyName("proof")]
    public required IOutMsgQueueProof Proof { get; init; }

    /// <inheritdoc/>
    public OutMsgQueueProofBroadcast() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public OutMsgQueueProofBroadcast(ref TLReader reader)
    {
        DestinationShard = new(ref reader);
        Block = new(ref reader);
        Limits = new(ref reader);
        Proof = reader.ReadSchema<IOutMsgQueueProof>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            DestinationShard.GetPayloadSize(false) +
            Block.GetPayloadSize(false) +
            Limits.GetPayloadSize(false) +
            Proof.GetPayloadSize(true);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(DestinationShard, false);
        writer.WriteSchema(Block, false);
        writer.WriteSchema(Limits, false);
        writer.WriteSchema(Proof, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new OutMsgQueueProofBroadcast(ref reader);
}
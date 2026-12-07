using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getOutMsgQueueProof " +
    "dst_shard:tonNode.shardId " +
    "blocks:(vector tonNode.blockIdExt) " +
    "limits:tonNode.importedMsgQueueLimits " +
    "= tonNode.OutMsgQueueProof"
)]
public record GetOutMsgQueueProof : TLSchema<GetOutMsgQueueProof>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("dst_shard")]
    public required ShardId DestinationShard { get; init; }

    [JsonPropertyName("blocks")]
    public required IReadOnlyList<TonNodeBlockIdExt> Blocks { get; init; }

    [JsonPropertyName("limits")]
    public required ImportedMsgQueueLimits Limits { get; init; }

    /// <inheritdoc/>
    public GetOutMsgQueueProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetOutMsgQueueProof(ref TLReader reader)
    {
        DestinationShard = new(ref reader);
        Blocks = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
        Limits = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            DestinationShard.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Blocks, false) +
            Limits.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(DestinationShard, false);
        writer.WriteSchemas(Blocks, false);
        writer.WriteSchema(Limits, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new GetOutMsgQueueProof(ref reader);
}
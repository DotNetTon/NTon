using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getShardArchiveInfo " +
    "masterchain_seqno:int " +
    "shard_prefix:tonNode.shardId " +
    "= tonNode.ArchiveInfo"
)]
public record GetShardArchiveInfo : TLSchema<GetShardArchiveInfo>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("masterchain_seqno")]
    public int MasterchainSeqNo { get; init; }

    [JsonPropertyName("shard_prefix")]
    public required ShardId ShardPrefix { get; init; }

    /// <inheritdoc/>
    public GetShardArchiveInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetShardArchiveInfo(ref TLReader reader)
    {
        MasterchainSeqNo = reader.ReadInt32();
        ShardPrefix = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ShardPrefix.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(MasterchainSeqNo);
        writer.WriteSchema(ShardPrefix, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetShardArchiveInfo(ref reader);
}
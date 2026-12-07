using System.Text.Json.Serialization;
using NTon.Base.TLB.Shard;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.shardId workchain:int shard:long = tonNode.ShardId")]
public record ShardId : TLSchema<ShardId>, IDeserializableTLSchema
{
    /// <inheritdoc cref="IBlockId.Workchain"/>
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    /// <inheritdoc cref="IBlockId.Shard"/>
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    /// <inheritdoc/>
    public ShardId() { }

    /// <inheritdoc/>
    public ShardId(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        Shard = reader.ReadInt64();
    }

    /// <inheritdoc/>
    public ShardId(IBlockId blockId)
    {
        Workchain = blockId.Workchain;
        Shard = blockId.Shard;
    }

    /// <inheritdoc/>
    public ShardId(ShardIdent shardIdent)
    {
        Workchain = shardIdent.WorkchainId;
        Shard = shardIdent.ShardId;
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.Write(Shard);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ShardId(ref reader);
}
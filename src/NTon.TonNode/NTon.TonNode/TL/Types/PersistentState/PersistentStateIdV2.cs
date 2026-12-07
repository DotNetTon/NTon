using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.persistentStateIdV2 " +
    "block:tonNode.blockIdExt " +
    "masterchain_block:tonNode.blockIdExt " +
    "effective_shard:long " +
    "= tonNode.PersistentStateIdV2"
)]
public record PersistentStateIdV2 : TLSchema<PersistentStateIdV2>, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("masterchain_block")]
    public required TonNodeBlockIdExt MasterchainBlock { get; init; }

    [JsonPropertyName("effective_shard")]
    public long EffectiveShard { get; init; }

    /// <inheritdoc/>
    public PersistentStateIdV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PersistentStateIdV2(ref TLReader reader)
    {
        Block = new(ref reader);
        MasterchainBlock = new(ref reader);
        EffectiveShard = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Block.GetPayloadSize(false) +
            MasterchainBlock.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.WriteSchema(MasterchainBlock, false);
        writer.Write(EffectiveShard);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PersistentStateIdV2(ref reader);
}
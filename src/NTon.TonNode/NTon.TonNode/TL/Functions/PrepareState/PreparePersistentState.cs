using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.preparePersistentState " +
    "block:tonNode.blockIdExt " +
    "masterchain_block:tonNode.blockIdExt " +
    "= tonNode.PreparedState"
)]
public record PreparePersistentState : TLSchema<PreparePersistentState>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("masterchain_block")]
    public required TonNodeBlockIdExt MasterchainBlock { get; init; }

    /// <inheritdoc/>
    public PreparePersistentState() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PreparePersistentState(ref TLReader reader)
    {
        Block = new(ref reader);
        MasterchainBlock = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Block.GetPayloadSize(false) +
            MasterchainBlock.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.WriteSchema(MasterchainBlock, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new PreparePersistentState(ref reader);
}
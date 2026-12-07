using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.newShardBlock block:tonNode.blockIdExt cc_seqno:int data:bytes = tonNode.NewShardBlock")]
public record NewShardBlock : TLSchema<NewShardBlock>, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("cc_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("data")]
    public required LazyTLBSchema<BlockDescription> Data { get; init; }

    /// <inheritdoc/>
    public NewShardBlock() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewShardBlock(ref TLReader reader)
    {
        Block = new(ref reader);
        CatchainSeqNo = reader.ReadUInt32();
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false) + Data.PayloadSize + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.Write(CatchainSeqNo);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new NewShardBlock(ref reader);
}
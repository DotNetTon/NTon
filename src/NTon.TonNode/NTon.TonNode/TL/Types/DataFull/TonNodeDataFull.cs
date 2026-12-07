using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.dataFull id:tonNode.blockIdExt proof:bytes block:bytes is_link:Bool = tonNode.DataFull")]
public record TonNodeDataFull : TLSchema<TonNodeDataFull>, IDataFullFilled
{
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("proof")]
    public ByteArray Proof { get; init; } = ByteArray.Empty;

    [JsonPropertyName("block")]
    public ByteArray Block { get; init; } = ByteArray.Empty;

    [JsonPropertyName("is_link")]
    public bool IsLink { get; init; }

    /// <inheritdoc/>
    public TonNodeDataFull() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TonNodeDataFull(BlockData blockData, bool isLink = false)
    {
        Id = blockData.Id;
        Proof = new(blockData.Proof.ToCell().ToBoC().ToBytes());
        Block = new(blockData.Block.ToCell().ToBoC().ToBytes());
        IsLink = isLink;
    }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public TonNodeDataFull(ref TLReader reader)
    {
        Id = new(ref reader);
        Proof = new(ref reader);
        Block = new(ref reader);
        IsLink = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            Proof.GetPayloadSize(false) +
            Block.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Proof, false);
        writer.WriteSchema(Block, false);
        writer.Write(IsLink);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeDataFull(ref reader);
}
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.prepareBlockProof block:tonNode.blockIdExt allow_partial:Bool = tonNode.PreparedProof")]
public record PrepareBlockProof : TLSchema<PrepareBlockProof>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("allow_partial")]
    public bool AllowPartial { get; init; }

    /// <inheritdoc/>
    public PrepareBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrepareBlockProof(ref TLReader reader)
    {
        Block = new(ref reader);
        AllowPartial = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.Write(AllowPartial);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PrepareBlockProof(ref reader);
}
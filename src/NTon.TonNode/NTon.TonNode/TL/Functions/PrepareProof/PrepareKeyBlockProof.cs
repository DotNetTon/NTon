using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.prepareKeyBlockProof block:tonNode.blockIdExt allow_partial:Bool = tonNode.PreparedProof")]
public record PrepareKeyBlockProof : TLSchema<PrepareKeyBlockProof>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("allow_partial")]
    public bool AllowPartial { get; init; }

    /// <inheritdoc/>
    public PrepareKeyBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrepareKeyBlockProof(ref TLReader reader)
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
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PrepareKeyBlockProof(ref reader);
}
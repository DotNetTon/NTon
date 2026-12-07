using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.prepareBlock block:tonNode.blockIdExt = tonNode.Prepared")]
public record PrepareBlock : TLSchema<PrepareBlock>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    /// <inheritdoc/>
    public PrepareBlock() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrepareBlock(ref TLReader reader) => Block = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PrepareBlock(ref reader);
}
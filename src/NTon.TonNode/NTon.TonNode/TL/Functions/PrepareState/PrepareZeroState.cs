using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.prepareZeroState block:tonNode.blockIdExt = tonNode.PreparedState")]
public record PrepareZeroState : TLSchema<PrepareZeroState>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    /// <inheritdoc/>
    public PrepareZeroState() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PrepareZeroState(ref TLReader reader) => Block = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PrepareZeroState(ref reader);
}
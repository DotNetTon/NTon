using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getNextKeyBlockIds block:tonNode.blockIdExt max_size:int = tonNode.KeyBlocks")]
public record GetNextKeyBlockIds : TLSchema<GetNextKeyBlockIds>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("max_size")]
    public int MaxSize { get; init; }

    /// <inheritdoc/>
    public GetNextKeyBlockIds() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetNextKeyBlockIds(ref TLReader reader)
    {
        Block = new(ref reader);
        MaxSize = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.Write(MaxSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetNextKeyBlockIds(ref reader);
}
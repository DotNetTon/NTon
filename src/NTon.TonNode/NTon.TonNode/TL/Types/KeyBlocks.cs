using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.keyBlocks blocks:(vector tonNode.blockIdExt) incomplete:Bool error:Bool = tonNode.KeyBlocks")]
public record KeyBlocks : TLSchema<KeyBlocks>, IDeserializableTLSchema
{
    [JsonPropertyName("blocks")]
    public required IReadOnlyList<TonNodeBlockIdExt> Blocks { get; init; }

    [JsonPropertyName("incomplete")]
    public bool Incomplete { get; init; }

    [JsonPropertyName("error")]
    public bool Error { get; init; }

    /// <inheritdoc/>
    public KeyBlocks() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public KeyBlocks(ref TLReader reader)
    {
        Blocks = reader.ReadSchemas<TonNodeBlockIdExt>().AsReadOnly();
        Incomplete = reader.ReadBool();
        Error = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Blocks, false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Blocks, false);
        writer.Write(Incomplete);
        writer.Write(Error);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new KeyBlocks(ref reader);
}
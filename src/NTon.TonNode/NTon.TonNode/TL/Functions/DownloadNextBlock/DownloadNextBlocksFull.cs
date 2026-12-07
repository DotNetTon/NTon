using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.downloadNextBlocksFull prev_block:tonNode.blockIdExt max_blocks:int = tonNode.NextBlocksFull")]
public record DownloadNextBlocksFull : TLSchema<DownloadNextBlocksFull>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("prev_block")]
    public required TonNodeBlockIdExt PrevBlock { get; init; }

    [JsonPropertyName("max_blocks")]
    public int MaxBlocks { get; init; }

    /// <inheritdoc/>
    public DownloadNextBlocksFull() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DownloadNextBlocksFull(ref TLReader reader)
    {
        PrevBlock = new(ref reader);
        MaxBlocks = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + PrevBlock.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(PrevBlock, false);
        writer.Write(MaxBlocks);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new DownloadNextBlocksFull(ref reader);
}
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.downloadNextBlockFull prev_block:tonNode.blockIdExt = tonNode.DataFull")]
public record DownloadNextBlockFull : TLSchema<DownloadNextBlockFull>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("prev_block")]
    public required TonNodeBlockIdExt PrevBlock { get; init; }

    /// <inheritdoc/>
    public DownloadNextBlockFull() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DownloadNextBlockFull(ref TLReader reader) => PrevBlock = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + PrevBlock.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(PrevBlock, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new DownloadNextBlockFull(ref reader);
}
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.downloadBlockProofLink block:tonNode.blockIdExt = tonNode.Data")]
public record DownloadBlockProofLink : TLSchema<DownloadBlockProofLink>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("block")]
    public required TonNodeBlockIdExt Block { get; init; }

    /// <inheritdoc/>
    public DownloadBlockProofLink() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DownloadBlockProofLink(ref TLReader reader) => Block = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new DownloadBlockProofLink(ref reader);
}
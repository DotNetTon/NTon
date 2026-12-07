using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.getArchiveSlice archive_id:long offset:long max_size:int = tonNode.Data")]
public record GetArchiveSlice : TLSchema<GetArchiveSlice>, ITonNodeTLSchema, IDeserializableTLSchema
{
    [JsonPropertyName("archive_id")]
    public long ArchiveId { get; init; }

    [JsonPropertyName("offset")]
    public long Offset { get; init; }

    [JsonPropertyName("max_size")]
    public int MaxSize { get; init; }

    /// <inheritdoc/>
    public GetArchiveSlice() { }

    /// <inheritdoc/>
    public GetArchiveSlice(ref TLReader reader)
    {
        ArchiveId = reader.ReadInt64();
        Offset = reader.ReadInt64();
        MaxSize = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 20;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(ArchiveId);
        writer.Write(Offset);
        writer.Write(MaxSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetArchiveSlice(ref reader);
}
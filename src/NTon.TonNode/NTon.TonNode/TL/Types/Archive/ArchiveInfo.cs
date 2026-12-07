using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.archiveInfo id:long = tonNode.ArchiveInfo")]
public record ArchiveInfo : TLSchema<ArchiveInfo>, ITonNodeArchive
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <inheritdoc/>
    public ArchiveInfo() { }

    /// <inheritdoc/>
    public ArchiveInfo(ref TLReader reader) => Id = reader.ReadInt64();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Id);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ArchiveInfo(ref reader);
}
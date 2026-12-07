using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.importedMsgQueueLimits max_bytes:int max_msgs:int = ImportedMsgQueueLimits")]
public record ImportedMsgQueueLimits : TLSchema<ImportedMsgQueueLimits>, IDeserializableTLSchema
{
    [JsonPropertyName("max_bytes")]
    public int MaxBytes { get; init; }

    [JsonPropertyName("max_msgs")]
    public int MaxMessages { get; init; }

    /// <inheritdoc/>
    public ImportedMsgQueueLimits() { }

    /// <inheritdoc/>
    public ImportedMsgQueueLimits(ref TLReader reader)
    {
        MaxBytes = reader.ReadInt32();
        MaxMessages = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(MaxBytes);
        writer.Write(MaxMessages);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new ImportedMsgQueueLimits(ref reader);
}
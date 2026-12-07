using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.downloadPersistentStateSliceV2 " +
    "state:tonNode.persistentStateIdV2 " +
    "offset:long " +
    "max_size:long " +
    "= tonNode.Data"
)]
public record DownloadPersistentStateSliceV2 :
    TLSchema<DownloadPersistentStateSliceV2>,
    ITonNodeTLSchema,
    IDeserializableTLSchema
{
    [JsonPropertyName("state")]
    public required PersistentStateIdV2 State { get; init; }

    [JsonPropertyName("offset")]
    public long Offset { get; init; }

    [JsonPropertyName("max_size")]
    public long MaxSize { get; init; }

    /// <inheritdoc/>
    public DownloadPersistentStateSliceV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DownloadPersistentStateSliceV2(ref TLReader reader)
    {
        State = new(ref reader);
        Offset = reader.ReadInt64();
        MaxSize = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + State.GetPayloadSize(false) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(State, false);
        writer.Write(Offset);
        writer.Write(MaxSize);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new DownloadPersistentStateSliceV2(ref reader);
}
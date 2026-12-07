using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.dataFullCompressed " +
    "id:tonNode.blockIdExt " +
    "flags:# " +
    "compressed:bytes " +
    "is_link:Bool " +
    "= tonNode.DataFull"
)]
public record DataFullCompressed : TLSchema<DataFullCompressed>, IDataFullFilled
{
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    [JsonPropertyName("compressed")]
    public ByteArray Compressed { get; init; } = ByteArray.Empty;

    [JsonIgnore]
    public ByteArray Proof { get; } = ByteArray.Empty;

    [JsonIgnore]
    public ByteArray Block { get; } = ByteArray.Empty;

    [JsonPropertyName("is_link")]
    public bool IsLink { get; init; }

    /// <inheritdoc/>
    public DataFullCompressed() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DataFullCompressed(ref TLReader reader)
    {
        Id = new(ref reader);
        Flags = reader.ReadUInt32();
        Compressed = new(ref reader);
        IsLink = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            Compressed.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Flags);
        writer.WriteSchema(Compressed, false);
        writer.Write(IsLink);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DataFullCompressed(ref reader);
}
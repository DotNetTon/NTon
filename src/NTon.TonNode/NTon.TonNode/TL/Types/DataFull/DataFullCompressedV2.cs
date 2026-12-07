using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.dataFullCompressedV2 " +
    "id:tonNode.blockIdExt " +
    "flags:# " +
    "proof:bytes " +
    "block_compressed:bytes " +
    "is_link:Bool " +
    "= tonNode.DataFull"
)]
public record DataFullCompressedV2 : TLSchema<DataFullCompressedV2>, IDataFullFilled
{
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    [JsonPropertyName("proof")]
    public ByteArray Proof { get; init; }

    [JsonPropertyName("block_compressed")]
    public ByteArray Block { get; init; } = ByteArray.Empty;

    [JsonPropertyName("is_link")]
    public bool IsLink { get; init; }

    /// <inheritdoc/>
    public DataFullCompressedV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DataFullCompressedV2(ref TLReader reader)
    {
        Id = new(ref reader);
        Flags = reader.ReadUInt32();
        Proof = new(ref reader);
        Block = new(ref reader);
        IsLink = reader.ReadBool();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return base.GetPayloadSize(withOpCode) +
               Id.GetPayloadSize(false) +
               Proof.GetPayloadSize(false) +
               Block.GetPayloadSize(false) +
               8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Flags);
        writer.WriteSchema(Proof, false);
        writer.WriteSchema(Block, false);
        writer.Write(IsLink);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DataFullCompressedV2(ref reader);
}
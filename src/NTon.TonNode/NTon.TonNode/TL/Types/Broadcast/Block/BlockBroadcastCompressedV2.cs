using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockBroadcastCompressedV2 " +
    "id:tonNode.blockIdExt " +
    "signature_set:tonNode.SignatureSet " +
    "flags:# " +
    "proof:bytes " +
    "data_compressed:bytes " +
    "= tonNode.Broadcast"
)]
public record BlockBroadcastCompressedV2 : TLSchema<BlockBroadcastCompressedV2>, ITonNodeBroadcast, IBlockBroadcast
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("signature_set")]
    public required ITLSignatureSet SignatureSet { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    [JsonPropertyName("proof")]
    public required LazyTLBSchema<BlockProof> Proof { get; init; }

    [JsonPropertyName("data_compressed")]
    public ByteArray DataCompressed { get; init; } = ByteArray.Empty;

    [JsonIgnore]
    public required Block Data { get; init; }
    ITLSignatureSet IBlockBroadcast.Signatures => SignatureSet;
    BlockProof IBlockBroadcast.Proof => Proof.Value;

    /// <inheritdoc/>
    public BlockBroadcastCompressedV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockBroadcastCompressedV2(ref TLReader reader)
    {
        Id = new(ref reader);
        SignatureSet = reader.ReadSchema<ITLSignatureSet>();
        Flags = reader.ReadUInt32();
        Proof = new(ref reader);
        DataCompressed = new(ref reader);
        Data = TLDataCompressor.DeserializeTLBSchema<Block>(DataCompressed.Span);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            SignatureSet.GetPayloadSize(true) +
            Proof.PayloadSize +
            DataCompressed.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(SignatureSet, true);
        writer.Write(Flags);
        Proof.Serialize(ref writer);
        writer.WriteSchema(DataCompressed, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new BlockBroadcastCompressedV2(ref reader);
}
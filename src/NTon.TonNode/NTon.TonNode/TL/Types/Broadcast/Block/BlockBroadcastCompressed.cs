using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TL;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockBroadcastCompressed " +
    "id:tonNode.blockIdExt " +
    "catchain_seqno:int " +
    "validator_set_hash:int " +
    "flags:# " +
    "compressed:bytes " +
    "= tonNode.Broadcast"
)]
public record BlockBroadcastCompressed : TLSchema<BlockBroadcastCompressed>, ITonNodeBroadcast, IBlockBroadcast
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("validator_set_hash")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    [JsonPropertyName("compressed")]
    public required BlockBroadcastCompressedData Compressed { get; init; }
    ITLSignatureSet IBlockBroadcast.Signatures => field ??= new SignatureSetOrdinary
    {
        CatchainSeqNo = CatchainSeqNo,
        ValidatorSetHash = ValidatorSetHash,
        Signatures = Compressed.Signatures
    };
    BlockProof IBlockBroadcast.Proof => Compressed.ProofData.Value;
    Block IBlockBroadcast.Data => Compressed.Data;

    private readonly int _compressedSize;

    /// <inheritdoc/>
    public BlockBroadcastCompressed() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockBroadcastCompressed(ref TLReader reader)
    {
        Id = new(ref reader);
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        Flags = reader.ReadUInt32();

        ReadOnlySpan<byte> compressedData = reader.ReadTLArray();
        _compressedSize = compressedData.Length;

        Compressed = TLDataCompressor.DeserializeSchema<BlockBroadcastCompressedData>(compressedData);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            TLArray.GetSize(_compressedSize) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException("LZ4 compression");

        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.Write(Flags);
        writer.WriteSchema(Compressed, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new BlockBroadcastCompressed(ref reader);
}
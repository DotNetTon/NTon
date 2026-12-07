using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockBroadcast " +
    "id:tonNode.blockIdExt " +
    "catchain_seqno:int " +
    "validator_set_hash:int " +
    "signatures:(vector tonNode.blockSignature) " +
    "proof:bytes " +
    "data:bytes " +
    "= tonNode.Broadcast"
)]
public record BlockBroadcast : TLSchema<BlockBroadcast>, ITonNodeBroadcast, IBlockBroadcast
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("validator_set_hash")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("signatures")]
    public required IReadOnlyList<BlockSignature> Signatures { get; init; }

    [JsonPropertyName("proof")]
    public required LazyTLBSchema<BlockProof> Proof { get; init; }

    [JsonPropertyName("data")]
    public required LazyTLBSchema<Block> Data { get; init; }
    ITLSignatureSet IBlockBroadcast.Signatures => field ??= new SignatureSetOrdinary
    {
        CatchainSeqNo = CatchainSeqNo,
        ValidatorSetHash = ValidatorSetHash,
        Signatures = Signatures
    };
    BlockProof IBlockBroadcast.Proof => Proof.Value;
    Block IBlockBroadcast.Data => Data.Value;

    /// <inheritdoc/>
    public BlockBroadcast() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockBroadcast(ref TLReader reader)
    {
        Id = new(ref reader);
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        Signatures = reader.ReadSchemas<BlockSignature>().AsReadOnly();
        Proof = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            ITLSchema.GetPayloadSize(Signatures, false) +
            Proof.PayloadSize +
            Data.PayloadSize +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchemas(Signatures, false);
        Proof.Serialize(ref writer);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockBroadcast(ref reader);
}
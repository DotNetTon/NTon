using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockBroadcastCompressed.data " +
    "signatures:(vector tonNode.blockSignature) " +
    "proof_data:bytes " +
    "= tonNode.blockBroadcaseCompressed.Data"
)]
public record BlockBroadcastCompressedData : TLSchema<BlockBroadcastCompressedData>, IDeserializableTLSchema
{
    [JsonPropertyName("signatures")]
    public required IReadOnlyList<BlockSignature> Signatures { get; init; }

    [JsonPropertyName("proof_data")]
    public required LazyTLBSchema<BlockProof> ProofData { get; init; }

    [JsonIgnore]
    public required Block Data { get; init; }

    /// <inheritdoc/>
    public BlockBroadcastCompressedData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockBroadcastCompressedData(ref TLReader reader)
    {
        Signatures = reader.ReadSchemas<BlockSignature>().AsReadOnly();
        ProofData = new(ref reader);
        Data = ProofData.Boc!.RootCells[1].Load<Block>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ITLSchema.GetPayloadSize(Signatures, false) +
            ProofData.PayloadSize;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Signatures, false);
        ProofData.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new BlockBroadcastCompressedData(ref reader);
}
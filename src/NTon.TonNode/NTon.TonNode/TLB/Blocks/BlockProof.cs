using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Proofs;
using NTon.TLB;

namespace NTon.TonNode.TLB.Blocks;

[TLBSchema("block_proof#c3 proof_for:BlockIdExt root:^Cell signatures:(Maybe ^BlockSignatures) = BlockProof")]
public record BlockProof : TLBSchema, IDeserializableTLBSchema<BlockProof>
{
    public const byte OpCode = 0xC3;

    [JsonPropertyName("proof_for")]
    public required BlockIdExt ProofFor { get; init; }

    [JsonPropertyName("root")]
    public required MerkleBlockProof Root { get; init; }

    [JsonPropertyName("signatures")]
    public BlockSignatures? Signatures { get; init; }

    /// <inheritdoc/>
    public BlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockProof(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        ProofFor = new(ref slice);
        Root = new(slice.LoadRef());
        Signatures = slice.LoadMaybeRef<BlockSignatures>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(ProofFor);
        builder.StoreRef(Root.Cell);
        builder.StoreMaybeRef(Signatures);
    }
    public static BlockProof Deserialize(ref CellSlice slice) => new(ref slice);
}
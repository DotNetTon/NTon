using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Proofs;
using NTon.TLB;

namespace NTon.TonNode.TLB.Blocks;

[TLBSchema("chain_empty$_ = ProofChain 0")]
[TLBSchema("chain_link$_ {n:#} root:^Cell prev:n?^(ProofChain n) = ProofChain (n + 1)")]
public record ProofChain : TLBSchema, IDeserializableTLBSchema<ProofChain>
{
    [JsonIgnore]
    public int Length => 1 + (Prev is not null ? 1 : 0);

    [JsonPropertyName("root")]
    public required MerkleBlockProof Root { get; init; }

    [JsonPropertyName("prev")]
    public ProofChain? Prev { get; init; }

    /// <inheritdoc/>
    public ProofChain() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ProofChain(ref CellSlice slice) : base(ref slice)
    {
        Root = new(slice.LoadRef());

        if (slice.RefsAvailable > 0)
            Prev = slice.LoadRef<ProofChain>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRef(Root.Cell);

        if (Prev is not null)
            builder.StoreRefSchema(Prev);
    }
    public static ProofChain Deserialize(ref CellSlice slice) => new(ref slice);
}
using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockLinkBack " +
    "to_key_block:Bool " +
    "from:tonNode.blockIdExt " +
    "to:tonNode.blockIdExt " +
    "dest_proof:bytes " +
    "proof:bytes " +
    "state_proof:bytes " +
    "= liteServer.BlockLink"
)]
public record BlockLinkBack : BlockLink<BlockLinkBack>, IDeserializableTLSchema
{
    public required MerkleBlockProof Proof { get; init; }
    public required MerkleShardStateProof StateProof { get; init; }

    /// <inheritdoc/>
    public BlockLinkBack() : base() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockLinkBack(ref TLReader reader) : base(ref reader)
    {
        Proof = new(Cell.FromBoC(reader.ReadTLArray()));
        StateProof = new(Cell.FromBoC(reader.ReadTLArray()));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode)/* +
            TLArray.GetSize(Proof.Length) +
            TLArray.GetSize(StateProof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        /*writer.AllocateBytes(Proof);
        writer.AllocateBytes(StateProof);*/
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockLinkBack(ref reader);
}
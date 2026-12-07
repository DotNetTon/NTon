using NTon.TLB.Cells.Bag;

namespace NTon.Proofs;

public class MerkleShardProof
{
    public MerkleBlockProof BlockProof { get; init; } = null!;
    public MerkleShardStateProof ShardStateProof { get; init; } = null!;
    public MerkleShardProof() { }
    public MerkleShardProof(BoC boc)
    {
        BlockProof = new(boc.RootCells[0]);
        ShardStateProof = new(boc.RootCells[1]);
    }
}
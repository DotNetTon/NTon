using NTon.Base.TLB.Blocks;
using NTon.TLB.Cells;

namespace NTon.Proofs;

public class MerkleBlockProof : MerkleProof<Block>
{
    public MerkleBlockProof(Block block) : base(block) { }
    public MerkleBlockProof(Cell cell) : base(cell) { }
    public virtual void Verify(Hash rootHash)
    {
        Verify();

        if (!Hash.Equals(rootHash))
            throw new Exception("RootHash not verified.");
    }
}
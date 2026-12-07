using NTon.Base.TLB.Shard;
using NTon.TLB.Cells;

namespace NTon.Proofs;

public class MerkleShardStateProof : MerkleProof<ShardStateUnsplit>
{
    public MerkleShardStateProof(ShardStateUnsplit data) : base(data) { }
    public MerkleShardStateProof(Cell cell) : base(cell) { }
}
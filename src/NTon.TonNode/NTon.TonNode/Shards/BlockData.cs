using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Blocks;
using NTon.TLB.Cells.Bag;
using NTon.TonNode.SignatureSet;
using NTon.TonNode.TL;
using NTon.TonNode.TLB.Blocks;

namespace NTon.TonNode;

public class BlockData
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required BlockProof Proof { get; init; }
    public required Block Block { get; init; }
    public ISignatureSet? Signatures { get; init; }
    public BlockData() { }

    [SetsRequiredMembers]
    public BlockData(IBlockBroadcast broadcast)
    {
        Id = broadcast.Id;
        Proof = broadcast.Proof;
        Block = broadcast.Data;
        Signatures = broadcast.Signatures;
    }

    [SetsRequiredMembers]
    public BlockData(IDataFullFilled blockData)
    {
        Id = blockData.Id;
        Proof = new BoC(blockData.Proof).Load<BlockProof>();
        Block = new BoC(blockData.Block).Load<Block>();
        Signatures = Proof.Signatures;
    }
}
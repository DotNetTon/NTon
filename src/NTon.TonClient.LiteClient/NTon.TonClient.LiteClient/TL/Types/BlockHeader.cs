using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockHeader " +
    "id:tonNode.blockIdExt " +
    "mode:# " +
    "header_proof:bytes " +
    "= liteServer.BlockHeader"
)]
public record BlockHeader : TLSchema<BlockHeader>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public BlockHeaderMode Mode { get; init; }
    public required MerkleBlockProof HeaderProof { get; init; }

    /// <inheritdoc/>
    public BlockHeader() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockHeader(ref TLReader reader)
    {
        Id = new(ref reader);
        Mode = (BlockHeaderMode)reader.ReadUInt32();
        HeaderProof = new(Cell.FromBoC(reader.ReadTLArray()));
        HeaderProof.Verify(Id.RootHash);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            //TLArray.GetSize(_headerProofBoc.GetPayloadSize()) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write((uint)Mode);
        //writer.WriteBoCAsTLArray(_headerProofBoc);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockHeader(ref reader);
}
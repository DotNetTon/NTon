using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Shard;
using NTon.Proofs;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.allShardsInfo id:tonNode.blockIdExt proof:bytes data:bytes = liteServer.AllShardsInfo")]
public record AllShardsInfo : TLSchema<AllShardsInfo>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required MerkleBlockProof Proof { get; init; }
    public required LazyTLBSchema<ShardHashes> Data { get; init; }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false);
        //TLArray.GetSize(_proofBoc.GetPayloadSize()) +
        //Data.PayloadSize;
    }

    /// <inheritdoc/>
    public AllShardsInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AllShardsInfo(ref TLReader reader)
    {
        Id = new(ref reader);
        Proof = new(Cell.FromBoC(reader.ReadTLArray()));
        Data = new(ref reader);

        Proof.Verify(Id.RootHash);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        //writer.WriteBoCAsTLArray(_proofBoc);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AllShardsInfo(ref reader);
}
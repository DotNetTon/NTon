using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.shardBlockLink id:tonNode.blockIdExt proof:bytes = liteServer.ShardBlockLink")]
public record ShardBlockLink : TLSchema<ShardBlockLink>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required MerkleBlockProof Proof { get; init; }

    /// <inheritdoc/>
    public ShardBlockLink() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardBlockLink(ref TLReader reader)
    {
        Id = new(ref reader);
        Proof = new(Cell.FromBoC(reader.ReadTLArray()));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false)/* +
            TLArray.GetSize(Proof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        //.AllocateBytes(Proof);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ShardBlockLink(ref reader);
}
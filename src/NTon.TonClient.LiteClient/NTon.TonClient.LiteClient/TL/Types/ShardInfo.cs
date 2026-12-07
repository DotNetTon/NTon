using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.BinaryTree;
using NTon.Base.TLB.Shard;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.shardInfo " +
    "id:tonNode.blockIdExt " +
    "shardblk:tonNode.blockIdExt " +
    "shard_proof:bytes " +
    "shard_descr:bytes " +
    "= liteServer.ShardInfo"
)]
public record ShardInfo : TLSchema<ShardInfo>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public required TonNodeBlockIdExt ShardBlock { get; init; }
    public required MerkleShardProof ShardProof { get; init; }
    public required BinTree<ShardDescription> ShardDescr { get; init; }

    /// <inheritdoc/>
    public ShardInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardInfo(ref TLReader reader)
    {
        Id = new(ref reader);
        ShardBlock = new(ref reader);
        ShardProof = new(new(reader.ReadTLArray()));

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();
        ShardDescr = bytes.Length > 0 ? Cell.FromBoC(bytes).Load<BinTree<ShardDescription>>() : [];
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ShardInfo(ref reader);
}
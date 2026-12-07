using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Shard;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockState " +
    "id:tonNode.blockIdExt " +
    "root_hash:int256 " +
    "file_hash:int256 " +
    "data:bytes " +
    "= liteServer.BlockState"
)]
public record BlockState : TLSchema<BlockState>, ILiteServerResponse
{
    public required TonNodeBlockIdExt Id { get; init; }
    public Hash RootHash { get; init; } = Hash.Zero;
    public Hash FileHash { get; init; } = Hash.Zero;
    public required LazyTLBSchema<ShardStateUnsplit> Data { get; init; }

    /// <inheritdoc/>
    public BlockState() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockState(ref TLReader reader)
    {
        Id = new(ref reader);
        RootHash = new(ref reader);
        FileHash = new(ref reader);
        Data = new(ref reader);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(RootHash, false);
        writer.WriteSchema(FileHash, false);
        Data.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockState(ref reader);
}
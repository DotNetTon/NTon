using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Shard;
using NTon.TLB;
using NTon.TonNode.TL;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("block_id_ext$_ " +
    "shard_id:ShardIdent " +
    "seq_no:uint32 " +
    "root_hash:bits256 " +
    "file_hash:bits256 " +
    "= BlockIdExt"
)]
public record BlockIdExt : TLBSchema, IDeserializableTLBSchema<BlockIdExt>
{
    /// <inheritdoc cref="IBlockId.Shard"/>
    [JsonPropertyName("shard_id")]
    public required ShardIdent ShardId { get; init; }

    /// <inheritdoc cref="IBlockId.SeqNo"/>
    [JsonPropertyName("seq_no")]
    public uint SeqNo { get; init; }

    /// <inheritdoc cref="IBlockIdExt.RootHash"/>
    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; } = Hash.Zero;

    /// <inheritdoc cref="IBlockIdExt.FileHash"/>
    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public BlockIdExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockIdExt(ref CellSlice slice) : base(ref slice)
    {
        ShardId = new(ref slice);
        SeqNo = slice.LoadUInt32();
        RootHash = new(ref slice);
        FileHash = new(ref slice);
    }
    public override int GetPayloadSize() => 544 + ShardId.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(ShardId);
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(RootHash);
        builder.StoreSchema(FileHash);
    }
    public static BlockIdExt Deserialize(ref CellSlice slice) => new(ref slice);
}
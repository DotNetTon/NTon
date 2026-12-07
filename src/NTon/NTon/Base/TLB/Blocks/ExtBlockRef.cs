using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TonNode.TL;

namespace NTon.Base.TLB.Blocks;

[TLBSchema("ext_blk_ref$_ " +
    "end_lt:uint64 " +
    "seq_no:uint32 " +
    "root_hash:bits256 " +
    "file_hash:bits256 " +
    "= ExtBlkRef"
)]
public record ExtBlockRef : TLBSchema, IDeserializableTLBSchema<ExtBlockRef>
{
    [JsonPropertyName("end_lt")]
    public ulong EndLt { get; init; }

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
    public ExtBlockRef() { }

    /// <inheritdoc/>
    public ExtBlockRef(ref CellSlice slice) : base(ref slice)
    {
        EndLt = slice.LoadUInt64();
        SeqNo = slice.LoadUInt32();
        RootHash = new(ref slice);
        FileHash = new(ref slice);
    }
    public override int GetPayloadSize() => 608;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt64(EndLt);
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(RootHash);
        builder.StoreSchema(FileHash);
    }
    public static ExtBlockRef Deserialize(ref CellSlice slice) => new(ref slice);
}
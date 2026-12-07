using NTon.Base.TLB;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Wallets.HighloadV3.TLB;

[TLBSchema("storage$_ " +
    "public_key:bits256 " +
    "subwallet_id:uint32 " +
    "old_queries:(HashmapE 14 ^Cell) " +
    "queries:(HashmapE 14 ^Cell) " +
    "last_clean_time:uint64 " +
    "timeout:uint22 " +
    "= Storage"
)]
public record WalletStorage : TLBSchema, IDeserializableTLBSchema<WalletStorage>
{
    public Hash PublicKey { get; init; } = Hash.Zero;
    public uint WalletId { get; init; } = HighloadV3R1.DefaultId;
    public HashMapE<TLBUInt16, Any> OldQueries { get; } = new(14);
    public HashMapE<TLBUInt16, Any> Queries { get; } = new(14);
    public ulong LastCleanTime { get; init; }
    public uint Timeout { get; init; } = 21600; // 6 hours

    /// <inheritdoc/>
    public WalletStorage() { }
    public WalletStorage(Hash publicKey, uint walletId)
    {
        PublicKey = publicKey;
        WalletId = walletId;
    }
    public WalletStorage(ReadOnlyMemory<byte> publicKey, uint walletId)
    {
        PublicKey = new(publicKey);
        WalletId = walletId;
    }

    /// <inheritdoc/>
    public WalletStorage(ref CellSlice slice) : base(ref slice)
    {
        PublicKey = new(ref slice);
        WalletId = slice.LoadUInt32();
        OldQueries.Deserialize(ref slice);
        Queries.Deserialize(ref slice);
        LastCleanTime = slice.LoadUInt64();
        Timeout = slice.LoadUInt32(22);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(PublicKey);
        builder.StoreUInt32(WalletId);
        builder.StoreSchema(OldQueries);
        builder.StoreSchema(Queries);
        builder.StoreUInt64(LastCleanTime);
        builder.StoreUInt32(Timeout, 22);
    }
    public static WalletStorage Deserialize(ref CellSlice slice) => new(ref slice);
}
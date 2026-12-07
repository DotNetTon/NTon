using NTon.Base.TLB;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("contract_state$_ " +
    "is_signature_allowed:(## 1) " +
    "seqno:# " +
    "wallet_id:(## 32) " +
    "public_key:(## 256) " +
    "extensions_dict:(HashmapE 256 int1) " +
    "= ContractState"
)]
public record WalletStorage : TLBSchema, IDeserializableTLBSchema<WalletStorage>, IBasicWalletStorage
{
    public bool IsSignatureAllowed { get; init; } = true;
    public uint SeqNo { get; init; }
    public uint WalletId { get; init; } = WalletV5.DefaultId;
    public Hash PublicKey { get; init; } = Hash.Zero;
    public HashMapE<Hash, Any> Extensions { get; } = new(Hash.BitsSize);

    /// <inheritdoc/>
    public WalletStorage() { }
    public WalletStorage(Hash publicKey, uint walletId)
    {
        PublicKey = publicKey;
        WalletId = walletId;
    }
    public WalletStorage(WalletCreationOptions options)
    {
        PublicKey = new(options.KeyPair.PublicKey);
        WalletId = options.WalletId;
    }

    /// <inheritdoc/>
    public WalletStorage(ref CellSlice slice) : base(ref slice)
    {
        IsSignatureAllowed = slice.LoadBit();
        SeqNo = slice.LoadUInt32();
        WalletId = slice.LoadUInt32();
        PublicKey = new(ref slice);
        Extensions.Deserialize(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(IsSignatureAllowed);
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(WalletId);
        builder.StoreSchema(PublicKey);
        builder.StoreSchema(Extensions);
    }
    public static WalletStorage Deserialize(ref CellSlice slice) => new(ref slice);
}
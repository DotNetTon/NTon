using NTon.TLB;

namespace NTon.Wallets.V3.TLB;

public record WalletStorage : TLBSchema, IBasicWalletStorage, IDeserializableTLBSchema<WalletStorage>
{
    public uint SeqNo { get; init; }
    public uint WalletId { get; init; } = IWallet.DefaultId;
    public Hash PublicKey { get; init; } = Hash.Zero;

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
        SeqNo = slice.LoadUInt32();
        WalletId = slice.LoadUInt32();
        PublicKey = new(ref slice);
    }
    public override int GetPayloadSize() => 320;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(WalletId);
        builder.StoreSchema(PublicKey);
    }
    public static WalletStorage Deserialize(ref CellSlice slice) => new(ref slice);
}
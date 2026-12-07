using NTon.Base.TLB;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Wallets.V4.TLB;

public record WalletStorage : TLBSchema, IBasicWalletStorage, IDeserializableTLBSchema<WalletStorage>
{
    public uint SeqNo { get; init; }
    public uint WalletId { get; init; } = IWallet.DefaultId;
    public Hash PublicKey { get; init; } = Hash.Zero;
    public HashMapE<PluginAddress, Any> Plugins { get; } = new(BitsHelper.BitsInByte + Hash.BitsSize);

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
        Plugins.Deserialize(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(WalletId);
        builder.StoreSchema(PublicKey);
        builder.StoreSchema(Plugins);
    }
    public static WalletStorage Deserialize(ref CellSlice slice) => new(ref slice);
}
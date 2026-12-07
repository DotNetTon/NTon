using NTon.TLB;

namespace NTon.Wallets.Tests.Mocks;

public record WalletStorageMock : TLBSchema, IBasicWalletStorage, IDeserializableTLBSchema<WalletStorageMock>
{
    public uint SeqNo { get; init; }
    public Hash PublicKey { get; init; } = Hash.Zero;
    public override int GetPayloadSize() => Hash.BitsSize + 32;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(PublicKey);
    }
    public static WalletStorageMock Deserialize(ref CellSlice slice)
    {
        return new()
        {
            SeqNo = slice.LoadUInt32(),
            PublicKey = new(ref slice)
        };
    }
}
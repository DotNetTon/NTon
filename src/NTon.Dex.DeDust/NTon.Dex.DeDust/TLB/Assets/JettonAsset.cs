using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema("jetton$0001 workchain_id:int8 address:uint256 = Asset")]
public record JettonAsset : Asset
{
    internal const byte OpCode = 0x1;

    /// <inheritdoc/>
    public JettonAsset() { }

    /// <inheritdoc/>
    public JettonAsset(IAddress address) : base(address) { }
    internal JettonAsset(ref CellSlice slice)
    {
        Workchain = (Workchain)slice.LoadUInt8();
        Address = new(ref slice);
    }
    public override int GetPayloadSize() => 268;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreUInt8((byte)Workchain);
        builder.StoreSchema(Address);
    }
}
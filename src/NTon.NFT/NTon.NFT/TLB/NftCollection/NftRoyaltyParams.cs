using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.NFT.TLB;

[TLBSchema("default#_ royalty_factor:uint16 royalty_base:uint16 royalty_address:MsgAddress = RoyaltyParams")]
public record NftRoyaltyParams :
    TLBSchema,
    IDeserializableTLBSchema<NftRoyaltyParams>,
    IDeserializableVmStackSchema<NftRoyaltyParams>,
    INftRoyaltyParams
{
    public ushort Numerator { get; init; }
    public ushort Denominator { get; init; }
    public MsgAddress Destination { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public NftRoyaltyParams() { }

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    public NftRoyaltyParams(ref VmStackReader reader)
    {
        Numerator = reader.LoadInteger<ushort>();
        Denominator = reader.LoadInteger<ushort>();
        Destination = reader.LoadTLBSchema<MsgAddress>();
    }

    /// <inheritdoc/>
    public NftRoyaltyParams(ref CellSlice slice) : base(ref slice)
    {
        Numerator = slice.LoadUInt16();
        Denominator = slice.LoadUInt16();
        Destination = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(Numerator);
        builder.StoreUInt16(Denominator);
        builder.StoreSchema(Destination);
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger(Numerator);
        writer.StoreInteger(Denominator);
        writer.StoreCellSlice(Destination);
    }
    public static NftRoyaltyParams Deserialize(ref CellSlice slice) => new(ref slice);
    public static NftRoyaltyParams Deserialize(ref VmStackReader reader) => new(ref reader);
}
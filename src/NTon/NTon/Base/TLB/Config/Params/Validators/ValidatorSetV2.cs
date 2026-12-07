using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Base.TLB.Config;

[TLBSchema("validators_ext#12 " +
    "utime_since:uint32 " +
    "utime_until:uint32 " +
    "total:(## 16) " +
    "main:(## 16) { main <= total } { main >= 1 } " +
    "total_weight:uint64 " +
    "list:(HashmapE 16 ValidatorDescr) " +
    "= ValidatorSet"
)]
public record ValidatorSetV2 : ValidatorSet
{
    internal const byte OpCode = 0x12;
    protected override Hm<TLBUInt16, ValidatorDescription> HashMap { get; init; }
        = new HashMapE<TLBUInt16, ValidatorDescription>(TLBUInt16.BitsCount);

    /// <inheritdoc/>
    public ValidatorSetV2(IReadOnlyList<ValidatorDescription> validators) : base(validators) { }

    /// <inheritdoc/>
    internal ValidatorSetV2(ref CellSlice slice) : base(ref slice)
    {
        ulong totalWeight = slice.LoadUInt64();
        List = GetValidatorList(ref slice, out ulong calculatedTotalWeight);

        if (totalWeight != calculatedTotalWeight)
        {
            throw new CellSliceException(
                $"The property '{nameof(TotalWeight)}' isn't equals to calculated total weight.",
                ref slice
            );
        }

        TotalWeight = calculatedTotalWeight;
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreUInt64(TotalWeight);
        builder.StoreSchema(HashMap);
    }
}
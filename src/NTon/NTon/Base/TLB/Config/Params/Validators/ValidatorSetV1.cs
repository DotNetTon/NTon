using System.Text.Json.Serialization;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Base.TLB.Config;

[TLBSchema("validators#11 " +
    "utime_since:uint32 " +
    "utime_until:uint32 " +
    "total:(## 16) " +
    "main:(## 16) { main <= total } { main >= 1 } " +
    "list:(Hashmap 16 ValidatorDescr) " +
    "= ValidatorSet"
)]
public record ValidatorSetV1 : ValidatorSet
{
    internal const byte OpCode = 0x11;

    [JsonIgnore]
    public override ulong TotalWeight => base.TotalWeight;
    protected override Hm<TLBUInt16, ValidatorDescription> HashMap { get; init; }
        = new HashMap<TLBUInt16, ValidatorDescription>(TLBUInt16.BitsCount);

    /// <inheritdoc/>
    public ValidatorSetV1(IReadOnlyList<ValidatorDescription> validators) : base(validators) { }

    /// <inheritdoc/>
    internal ValidatorSetV1(ref CellSlice slice) : base(ref slice)
    {
        List = GetValidatorList(ref slice, out ulong calculatedTotalWeight);
        TotalWeight = calculatedTotalWeight;
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(HashMap);
    }
}
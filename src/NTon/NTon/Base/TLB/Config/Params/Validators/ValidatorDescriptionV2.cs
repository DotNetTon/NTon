using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("validator_addr#73 public_key:SigPubKey weight:uint64 adnl_addr:bits256 = ValidatorDescr")]
public record ValidatorDescriptionV2 : ValidatorDescription
{
    internal const byte OpCode = 0x73;

    /// <inheritdoc/>
    public ValidatorDescriptionV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ValidatorDescriptionV2(ref CellSlice slice) : base(ref slice) => AdnlAddress = new(ref slice);
    public override int GetPayloadSize() => 616;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
        builder.StoreSchema(AdnlAddress);
    }
}
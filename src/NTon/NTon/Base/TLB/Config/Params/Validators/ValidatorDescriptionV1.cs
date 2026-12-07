using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("validator#53 public_key:SigPubKey weight:uint64 = ValidatorDescr")]
public record ValidatorDescriptionV1 : ValidatorDescription
{
    internal const byte OpCode = 0x53;

    [JsonIgnore]
    public override Hash AdnlAddress
    {
        get => base.AdnlAddress;
        init => throw new NotSupportedException(
            $"The '{nameof(ValidatorDescriptionV1)}' does not support setting the '{nameof(AdnlAddress)}' property. "
        );
    }

    /// <inheritdoc/>
    public ValidatorDescriptionV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ValidatorDescriptionV1(ref CellSlice slice) : base(ref slice) { }
    public override int GetPayloadSize() => 360;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        base.Serialize(ref builder);
    }
}
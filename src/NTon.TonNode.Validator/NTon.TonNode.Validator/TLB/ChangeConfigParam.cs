using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.TLB;

namespace NTon.TonNode.Validator.TLB;

[TLBSchema(0x43665021, "change_config_param#43665021 " +
    "seqno:uint32 " +
    "valid_until:uint32 " +
    "param_id:int32 " +
    "param_value:^Cell " +
    "= ExternalMsgBody"
)]
public record ChangeConfigParam :
    OpCodeTLBSchema<ChangeConfigParam>,
    IDeserializableTLBSchema<ChangeConfigParam>
{
    public uint SeqNo { get; init; }
    public uint ValidUntil { get; init; }
    public int ParamId { get; init; }
    public required ITLBSchema ParamValue { get; init; }

    /// <inheritdoc/>
    public ChangeConfigParam() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ChangeConfigParam(ref CellSlice slice) : base(ref slice)
    {
        SeqNo = slice.LoadUInt32();
        ValidUntil = slice.LoadUInt32();
        ParamId = slice.LoadInt32();
        ParamValue = slice.LoadRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(ValidUntil);
        builder.StoreInt32(ParamId);
        builder.StoreRefSchema(ParamValue);
    }
    public static ChangeConfigParam Deserialize(ref CellSlice slice) => new(ref slice);
}
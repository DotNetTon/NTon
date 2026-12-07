using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema("provide_lp#37c096df " +
    "token_wallet1:MsgAddress " +
    "refund_address:MsgAddress " +
    "excesses_address:MsgAddress " +
    "tx_deadline:uint64 " +
    "cross_provide_lp_body:^[" +
    "min_lp_out:Coins " +
    "to_address:MsgAddress " +
    "both_positive:uint1 " +
    "fwd_amount:Coins " +
    "custom_payload:(Maybe ^Cell)" +
    "] " +
    "= DexPayload"
)]
public record RouterV2ProvideLiquidity :
    DexPayload<CrossProvideLiquidityBody>,
    IDeserializableTLBSchema<RouterV2ProvideLiquidity>
{
    public const uint OpCode = 0x37C096DF;
    protected override uint InternalOpCode => OpCode;

    /// <inheritdoc/>
    public RouterV2ProvideLiquidity() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RouterV2ProvideLiquidity(ref CellSlice slice) : base(ref slice) { }
    public static RouterV2ProvideLiquidity Deserialize(ref CellSlice slice) => new(ref slice);
}
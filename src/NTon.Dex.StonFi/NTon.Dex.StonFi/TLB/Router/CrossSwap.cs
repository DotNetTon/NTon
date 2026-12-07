using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema("cross_swap#69cf1a5b " +
    "token_wallet1:MsgAddress " +
    "refund_address:MsgAddress " +
    "excesses_address:MsgAddress " +
    "tx_deadline:uint64 " +
    "cross_swap_body:^[" +
    "min_out:Coins " +
    "receiver:MsgAddress " +
    "fwd_gas:Coins " +
    "custom_payload:(Maybe ^Cell) " +
    "refund_fwd_gas:Coins " +
    "refund_payload:(Maybe ^Cell) " +
    "ref_fee:uint16 " +
    "ref_address:MsgAddress" +
    "] " +
    "= DexPayload"
)]
public record CrossSwap : DexPayload<CrossSwapBody>, IDeserializableTLBSchema<CrossSwap>
{
    public const uint OpCode = 0x69CF1A5B;
    protected override uint InternalOpCode => OpCode;

    /// <inheritdoc/>
    public CrossSwap() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CrossSwap(ref CellSlice slice) : base(ref slice) { }
    public static CrossSwap Deserialize(ref CellSlice slice) => new(ref slice);
}
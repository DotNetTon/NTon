using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// Swap tokens.
/// <para>
/// This message is received when the Router's Jetton token wallet sends a message upon confirmation of token transfer from a user with a custom payload.
/// The Router then sends a swap message to the appropriate pool contract address.
/// </para>
/// <para>Check <see href="https://docs.ston.fi/docs/developer-section/api-reference-v2/example_swap">examples</see> for in-depth message flow.</para>
/// </summary>
[TLBSchema("swap#6664de2a " +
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
public record RouterV2Swap : DexPayload<CrossSwapBody>, IDeserializableTLBSchema<RouterV2Swap>
{
    public const uint OpCode = 0x6664DE2A;
    protected override uint InternalOpCode => OpCode;

    /// <inheritdoc/>
    public RouterV2Swap() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RouterV2Swap(ref CellSlice slice) : base(ref slice) { }
    public static RouterV2Swap Deserialize(ref CellSlice slice) => new(ref slice);
}
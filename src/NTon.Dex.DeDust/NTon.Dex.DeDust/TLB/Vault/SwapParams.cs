using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// Set of parameters relevant for the entire swap.
/// </summary>
[TLBSchema("swap_params#_ " +
    "deadline:Timestamp " +
    "recipient_addr:MsgAddressInt " +
    "referral_addr:MsgAddress " +
    "fulfill_payload:(Maybe ^Cell) " +
    "reject_payload:(Maybe ^Cell) " +
    "= SwapParams"
)]
public record SwapParams : TLBSchema, IDeserializableTLBSchema<SwapParams>
{
    /// <summary>
    /// Specifies a deadline for the swap.
    /// If the swap reaches the Pool after this time, it will be rejected.
    /// Default: 0 (disabled).
    /// </summary>
    public NTon.Base.TLB.Integers.UInt32 Deadline { get; init; } = 0;

    /// <summary>
    /// Specifies an address where funds will be sent after the swap.
    /// Default: sender's address.
    /// </summary>
    public MsgAddress RecipientAddr { get; init; } = MsgAddress.None;

    /// <summary>
    /// Referral address.
    /// Required for the Referral Program.
    /// </summary>
    public MsgAddress ReferralAddr { get; init; } = MsgAddress.None;

    /// <summary>
    /// Custom payload that will be attached to the fund transfer upon a successful swap.
    /// </summary>
    public ITLBSchema? FulfillPayload { get; init; }

    /// <summary>
    /// Custom payload that will be attached to the fund transfer upon a rejected swap.
    /// </summary>
    public ITLBSchema? RejectPayload { get; init; }

    /// <inheritdoc/>
    public SwapParams() { }

    /// <inheritdoc/>
    public SwapParams(ref CellSlice slice) : base(ref slice)
    {
        Deadline = new(ref slice);
        RecipientAddr = slice.Load<MsgAddress>();
        ReferralAddr = slice.Load<MsgAddress>();
        FulfillPayload = slice.LoadMaybeRef<Any>();
        RejectPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Deadline);
        builder.StoreSchema(RecipientAddr);
        builder.StoreSchema(ReferralAddr);
        builder.StoreMaybeRef(FulfillPayload);
        builder.StoreMaybeRef(RejectPayload);
    }
    public static SwapParams Deserialize(ref CellSlice slice) => new(ref slice);
}
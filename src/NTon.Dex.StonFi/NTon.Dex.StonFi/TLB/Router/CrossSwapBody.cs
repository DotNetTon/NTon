using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Jetton.TLB;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

public record CrossSwapBody : TLBSchema, IDeserializableTLBSchema<CrossSwapBody>
{
    /// <summary>
    /// Minimum required amount of tokens to receive.
    /// </summary>
    public Coins MinOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Address where tokens will be sent after swap.
    /// </summary>
    public MsgAddress Receiver { get; init; } = MsgAddress.None;

    /// <summary>
    /// Gas used to forward a message in <see cref="JettonTransferNotify"/> after swap if <see cref="CustomPayload"/> is present
    /// </summary>
    public Coins ForwardGas { get; init; } = Coins.Zero;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> after swap.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// Gas used to forward a message in <see cref="JettonTransferNotify"/> if swap fails if <see cref="RefundPayload"/> is present.
    /// </summary>
    public Coins RefundForwardGas { get; init; } = Coins.Zero;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> if swap fails.
    /// </summary>
    public ITLBSchema? RefundPayload { get; init; }

    /// <summary>
    /// Referral fee.
    /// </summary>
    public ushort ReferralFee { get; init; }

    /// <summary>
    /// Referral address.
    /// </summary>
    public MsgAddress ReferralAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public CrossSwapBody() { }

    /// <inheritdoc/>
    public CrossSwapBody(ref CellSlice slice) : base(ref slice)
    {
        MinOut = new(ref slice);
        Receiver = slice.Load<MsgAddress>();
        ForwardGas = new(ref slice);
        CustomPayload = slice.LoadMaybeRef<Any>();
        RefundForwardGas = new(ref slice);
        RefundPayload = slice.LoadMaybeRef<Any>();
        ReferralFee = slice.LoadUInt16();
        ReferralAddress = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(MinOut);
        builder.StoreSchema(Receiver);
        builder.StoreSchema(ForwardGas);
        builder.StoreMaybeRef(CustomPayload);
        builder.StoreSchema(RefundForwardGas);
        builder.StoreMaybeRef(RefundPayload);
        builder.StoreUInt16(ReferralFee);
        builder.StoreSchema(ReferralAddress);
    }
    public static CrossSwapBody Deserialize(ref CellSlice slice) => new(ref slice);
}
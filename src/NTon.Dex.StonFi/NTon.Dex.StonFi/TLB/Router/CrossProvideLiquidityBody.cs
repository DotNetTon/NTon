using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Jetton.TLB;
using NTon.TLB;

namespace NTon.Dex.StonFi.TLB;

public record CrossProvideLiquidityBody : TLBSchema, IDeserializableTLBSchema<CrossProvideLiquidityBody>
{
    /// <summary>
    /// Minimum required amount of received new liquidity tokens (in basic token units).
    /// </summary>
    public Coins MinLpOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Address where lp tokens will be sent.
    /// </summary>
    public MsgAddress ToUser { get; init; } = MsgAddress.None;

    /// <summary>
    /// Trigger liquidity deposit only if both token amounts are non-zero.
    /// </summary>
    public bool BothPositive { get; init; }

    /// <summary>
    /// Forward amount used to send <see cref="CustomPayload"/> (if present) in <see cref="JettonTransferNotify"/>.
    /// </summary>
    public Coins ForwardAmount { get; init; } = Coins.Zero;

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/> upon receiving tokens.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <inheritdoc/>
    public CrossProvideLiquidityBody() { }

    /// <inheritdoc/>
    public CrossProvideLiquidityBody(ref CellSlice slice) : base(ref slice)
    {
        MinLpOut = new(ref slice);
        ToUser = slice.Load<MsgAddress>();
        BothPositive = slice.LoadBit();
        ForwardAmount = new(ref slice);
        CustomPayload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(MinLpOut);
        builder.StoreSchema(ToUser);
        builder.StoreBit(BothPositive);
        builder.StoreSchema(ForwardAmount);
        builder.StoreMaybeRef(CustomPayload);
    }
    public static CrossProvideLiquidityBody Deserialize(ref CellSlice slice) => new(ref slice);
}
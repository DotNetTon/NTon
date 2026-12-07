using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x9C610DE3, "swap#9c610de3 " +
    "asset_in:Asset " +
    "asset_out:Asset " +
    "amount_in:Coins " +
    "amount_out:Coins " +
    "^[ " +
    "sender_addr:MsgAddressInt " +
    "referral_addr:MsgAddress " +
    "reserve0:Coins " +
    "reserve1:Coins " +
    "] " +
    "= ExtOutMsgBody"
)]
public record SwapEvent : OpCodeTLBSchema<SwapEvent>, IDeserializableTLBSchema<SwapEvent>
{
    /// <summary>
    /// The asset provided by the user.
    /// </summary>
    public required Asset AssetIn { get; init; }

    /// <summary>
    /// The asset received by the user.
    /// </summary>
    public required Asset AssetOut { get; init; }

    /// <summary>
    /// Amount of <see cref="AssetIn"/> supplied by the user.
    /// </summary>
    public Coins AmountIn { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of <see cref="AssetOut"/> received by the user.
    /// </summary>
    public Coins AmountOut { get; init; } = Coins.Zero;

    /// <summary>
    /// Address of the contract that initiated the swap.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }

    /// <summary>
    /// Referral address. Required for the Referral Program.
    /// </summary>
    public MsgAddress ReferralAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Amount of asset0 remaining in reserve after the swap.
    /// </summary>
    public Coins Reserve0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset1 remaining in reserve after the swap.
    /// </summary>
    public Coins Reserve1 { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public SwapEvent() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SwapEvent(ref CellSlice slice) : base(ref slice)
    {
        AssetIn = slice.Load<Asset>();
        AssetOut = slice.Load<Asset>();
        AmountIn = new(ref slice);
        AmountOut = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        SenderAddress = innerSlice.Load<MsgAddressInt>();
        ReferralAddress = innerSlice.Load<MsgAddress>();
        Reserve0 = new(ref innerSlice);
        Reserve1 = new(ref innerSlice);

        innerSlice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(AssetIn);
        builder.StoreSchema(AssetOut);
        builder.StoreSchema(AmountIn);
        builder.StoreSchema(AmountOut);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(SenderAddress);
        innerBuilder.StoreSchema(ReferralAddress);
        innerBuilder.StoreSchema(Reserve0);
        innerBuilder.StoreSchema(Reserve1);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static SwapEvent Deserialize(ref CellSlice slice) => new(ref slice);
}
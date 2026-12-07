using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x3AA870A6, "withdrawal#3aa870a6 " +
    "sender_addr:MsgAddressInt " +
    "liquidity:Coins " +
    "amount0:Coins " +
    "amount1:Coins " +
    "reserve0:Coins " +
    "reserve1:Coins " +
    "= ExtOutMsgBody"
)]
public record WithdrawalEvent : OpCodeTLBSchema<WithdrawalEvent>, IDeserializableTLBSchema<WithdrawalEvent>
{
    /// <summary>
    /// Address of the contract that initiated the withdrawal.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }

    /// <summary>
    /// Amount of LP tokens burned by the sender.
    /// </summary>
    public Coins Liquidity { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset0 sent to the sender.
    /// </summary>
    public Coins Amount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset1 sent to the sender.
    /// </summary>
    public Coins Amount1 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset0 remaining in reserve after the withdrawal.
    /// </summary>
    public Coins Reserve0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset1 remaining in reserve after the withdrawal.
    /// </summary>
    public Coins Reserve1 { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public WithdrawalEvent() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public WithdrawalEvent(ref CellSlice slice) : base(ref slice)
    {
        SenderAddress = slice.Load<MsgAddressInt>();
        Liquidity = new(ref slice);
        Amount0 = new(ref slice);
        Amount1 = new(ref slice);
        Reserve0 = new(ref slice);
        Reserve1 = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(SenderAddress);
        builder.StoreSchema(Liquidity);
        builder.StoreSchema(Amount0);
        builder.StoreSchema(Amount1);
        builder.StoreSchema(Reserve0);
        builder.StoreSchema(Reserve1);
    }
    public static WithdrawalEvent Deserialize(ref CellSlice slice) => new(ref slice);
}
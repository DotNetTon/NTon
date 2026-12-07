using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xB544F4A4, "deposit#b544f4a4 " +
    "sender_addr:MsgAddressInt " +
    "amount0:Coins " +
    "amount1:Coins " +
    "reserve0:Coins " +
    "reserve1:Coins " +
    "liquidity:Coins " +
    "= ExtOutMsgBody"
)]
public record DepositEvent : OpCodeTLBSchema<DepositEvent>, IDeserializableTLBSchema<DepositEvent>
{
    /// <summary>
    /// Address of the contract that initiated the deposit.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }

    /// <summary>
    /// Amount of asset0 provided by the sender.
    /// </summary>
    public Coins Amount0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Amount of asset1 provided by the sender.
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

    /// <summary>
    /// Amount of LP tokens issued for the sender.
    /// </summary>
    public Coins Liquidity { get; init; } = Coins.Zero;

    /// <inheritdoc/>
    public DepositEvent() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DepositEvent(ref CellSlice slice) : base(ref slice)
    {
        SenderAddress = slice.Load<MsgAddressInt>();
        Amount0 = new(ref slice);
        Amount1 = new(ref slice);
        Reserve0 = new(ref slice);
        Reserve1 = new(ref slice);
        Liquidity = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreSchema(SenderAddress);
        builder.StoreSchema(Amount0);
        builder.StoreSchema(Amount1);
        builder.StoreSchema(Reserve0);
        builder.StoreSchema(Reserve1);
        builder.StoreSchema(Liquidity);
    }
    public static DepositEvent Deserialize(ref CellSlice slice) => new(ref slice);
}
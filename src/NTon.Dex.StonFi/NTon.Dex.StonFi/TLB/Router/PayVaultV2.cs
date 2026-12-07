using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

[TLBSchema(0x63381632, "pay_vault#63381632 " +
    "query_id:uint64 " +
    "owner:MsgAddress " +
    "excesses_address:MsgAddress " +
    "additional_info:^[" +
    "amount0_out:Coins " +
    "token0_address:MsgAddress " +
    "amount1_out:Coins " +
    "token1_address:MsgAddress" +
    "] " +
    "= InternalMsgBody"
)]
public record PayVaultV2 :
    OpCodeTLBSchema<PayVaultV2>,
    IDeserializableTLBSchema<PayVaultV2>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Address of a receiver.
    /// </summary>
    public MsgAddress ToAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address where TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessesAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Amount of the first Jetton token (in basic token units).
    /// </summary>
    public Coins Amount0Out { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of the Router's wallet of the first Jetton.
    /// </summary>
    public MsgAddress Token0Address { get; init; } = MsgAddress.None;

    /// <summary>
    /// Amount of the second Jetton token(in basic token units).
    /// </summary>
    public Coins Amount1Out { get; init; } = Coins.Zero;

    /// <summary>
    /// The address of the Router's wallet of the second Jetton.
    /// </summary>
    public MsgAddress Token1Address { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public PayVaultV2() { }

    /// <inheritdoc/>
    public PayVaultV2(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        ToAddress = slice.Load<MsgAddress>();
        ExcessesAddress = slice.Load<MsgAddress>();

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        Amount0Out = new(ref innerSlice);
        Token0Address = innerSlice.Load<MsgAddress>();
        Amount1Out = new(ref innerSlice);
        Token1Address = innerSlice.Load<MsgAddress>();

        innerSlice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(ToAddress);
        builder.StoreSchema(ExcessesAddress);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(Amount0Out);
        innerBuilder.StoreSchema(Token0Address);
        innerBuilder.StoreSchema(Amount1Out);
        innerBuilder.StoreSchema(Token1Address);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static PayVaultV2 Deserialize(ref CellSlice slice) => new(ref slice);
}
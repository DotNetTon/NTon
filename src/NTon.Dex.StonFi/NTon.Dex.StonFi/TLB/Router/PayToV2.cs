using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.StonFi.TLB;

/// <seealso href="https://docs.ston.fi/docs/developer-section/api-reference-v2/router#pay_to-0x657b54f5"/>
[TLBSchema(0x657B54F5, "pay_to#657b54f5 " +
    "query_id:uint64 " +
    "to_address:MsgAddress " +
    "excesses_address:MsgAddress " +
    "original_caller:MsgAddress " +
    "exit_code:uint32 " +
    "custom_payload:(Maybe ^Cell) " +
    "additional_info:^[" +
    "fwd_ton_amount:Coins " +
    "amount0_out:Coins " +
    "token0_address:MsgAddress " +
    "amount1_out:Coins " +
    "token1_address:MsgAddress" +
    "] " +
    "= InternalMsgBody"
)]
public record PayToV2 :
    OpCodeTLBSchema<PayToV2>,
    IDeserializableTLBSchema<PayToV2>,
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
    /// Address of the original tx sender.
    /// </summary>
    public MsgAddress OriginalCaller { get; init; } = MsgAddress.None;

    /// <summary>
    /// Exit code.
    /// </summary>
    public uint ExitCode { get; init; }

    /// <summary>
    /// Payload sent in <see cref="JettonTransferNotify"/>.
    /// </summary>
    public ITLBSchema? CustomPayload { get; init; }

    /// <summary>
    /// Gas used to forward <see cref="CustomPayload"/> if present.
    /// </summary>
    public Coins ForwardTonAmount { get; init; } = Coins.Zero;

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
    public PayToV2() { }

    /// <inheritdoc/>
    public PayToV2(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        ToAddress = slice.Load<MsgAddress>();
        ExcessesAddress = slice.Load<MsgAddress>();
        OriginalCaller = slice.Load<MsgAddress>();
        ExitCode = slice.LoadUInt32();
        CustomPayload = slice.LoadMaybeRef<Any>();

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        ForwardTonAmount = new(ref innerSlice);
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
        builder.StoreSchema(OriginalCaller);
        builder .StoreUInt32(ExitCode);
        builder.StoreMaybeRef(CustomPayload);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(ForwardTonAmount);
        innerBuilder.StoreSchema(Amount0Out);
        innerBuilder.StoreSchema(Token0Address);
        innerBuilder.StoreSchema(Amount1Out);
        innerBuilder.StoreSchema(Token1Address);

        builder.StoreRef(innerBuilder.EndCell());
    }
    public static PayToV2 Deserialize(ref CellSlice slice) => new(ref slice);
}
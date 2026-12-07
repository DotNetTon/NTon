using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0xAD4EB6F5, "PayoutFromPool")]
public record PayoutFromPool :
    OpCodeTLBSchema<PayoutFromPool>,
    IDeserializableTLBSchema<PayoutFromPool>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Cell Proof { get; init; } = Cell.Empty;

    /// <summary>
    /// TON amount for the swap.
    /// </summary>
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// Specifies an address where funds will be sent after the swap.
    /// Default: sender's address.
    /// </summary>
    public MsgAddress RecipientAddr { get; init; } = MsgAddress.None;
    public ITLBSchema? Payload { get; init; }

    /// <inheritdoc/>
    public PayoutFromPool() { }

    /// <inheritdoc/>
    public PayoutFromPool(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Proof = slice.LoadRef();
        Amount = new(ref slice);
        RecipientAddr = slice.Load<MsgAddress>();
        Payload = slice.LoadMaybeRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreRef(Proof);
        builder.StoreSchema(Amount);
        builder.StoreSchema(RecipientAddr);
        builder.StoreMaybeRef(Payload);
    }
    public static PayoutFromPool Deserialize(ref CellSlice slice) => new(ref slice);
}
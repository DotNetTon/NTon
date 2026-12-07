using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema(0x72ACA8AA, "SwapPeer")]
public record SwapPeer :
    OpCodeTLBSchema<SwapPeer>,
    IDeserializableTLBSchema<SwapPeer>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public Cell Proof { get; init; } = Cell.Empty;
    public required Asset Asset { get; init; }
    public Coins Amount { get; init; } = Coins.Zero;

    /// <summary>
    /// Address of the contract that initiated the swap.
    /// </summary>
    public required MsgAddressInt SenderAddress { get; init; }

    /// <inheritdoc cref="SwapStepParams"/>
    public required SwapStepParams Current { get; init; }

    /// <inheritdoc cref="SwapParams"/>
    public required SwapParams Params { get; init; }

    /// <inheritdoc/>
    public SwapPeer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SwapPeer(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Proof = slice.LoadRef();
        Asset = slice.Load<Asset>();
        Amount = new(ref slice);
        SenderAddress = slice.Load<MsgAddressInt>();
        Current = new(ref slice);
        Params = slice.LoadRef<SwapParams>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreRef(Proof);
        builder.StoreSchema(Asset);
        builder.StoreSchema(Amount);
        builder.StoreSchema(SenderAddress);
        builder.StoreSchema(Current);
        builder.StoreRefSchema(Params);
    }
    public static SwapPeer Deserialize(ref CellSlice slice) => new(ref slice);
}
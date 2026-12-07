using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

[TLBSchema(0x2C76B973, "provide_wallet_address " +
    "query_id:uint64 " +
    "owner_address:MsgAddress " +
    "include_owner_address:Bool " +
    "= InternalMsgBody"
)]
public record JettonProvideWalletAddress :
    OpCodeTLBSchema<JettonProvideWalletAddress>,
    IDeserializableTLBSchema<JettonProvideWalletAddress>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public MsgAddress OwnerAddress { get; init; } = MsgAddress.None;
    public bool IncludeOwnerAddress { get; init; }

    /// <inheritdoc/>
    public JettonProvideWalletAddress() { }

    /// <inheritdoc/>
    public JettonProvideWalletAddress(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        OwnerAddress = slice.Load<MsgAddress>();
        IncludeOwnerAddress = slice.LoadBit();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(OwnerAddress);
        builder.StoreBit(IncludeOwnerAddress);
    }
    public static JettonProvideWalletAddress Deserialize(ref CellSlice slice) => new(ref slice);
}
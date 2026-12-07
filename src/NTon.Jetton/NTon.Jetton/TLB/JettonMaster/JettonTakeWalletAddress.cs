using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

[TLBSchema(0xD1735400, "take_wallet_address " +
    "query_id:uint64 " +
    "address:MsgAddress " +
    "included_address:(Maybe ^MsgAddress) " +
    "= InternalMsgBody"
)]
public record JettonTakeWalletAddress :
    OpCodeTLBSchema<JettonTakeWalletAddress>,
    IDeserializableTLBSchema<JettonTakeWalletAddress>,
    IQuerySchema
{
    public ulong QueryId { get; init; }
    public MsgAddress Address { get; init; } = MsgAddress.None;
    public MsgAddress? IncludedAddress { get; init; }

    /// <inheritdoc/>
    public JettonTakeWalletAddress() { }

    /// <inheritdoc/>
    public JettonTakeWalletAddress(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        Address = slice.Load<MsgAddress>();
        IncludedAddress = slice.LoadMaybeRef<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(Address);
        builder.StoreMaybeRef(IncludedAddress);
    }
    public static JettonTakeWalletAddress Deserialize(ref CellSlice slice) => new(ref slice);
}
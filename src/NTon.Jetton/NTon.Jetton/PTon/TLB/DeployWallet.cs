using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.PTon.TLB;

[TLBSchema(0x4F5F4313, "deploy_wallet#4f5f4313 " +
    "query_id:uint64 " +
    "owner_address:MsgAddress " +
    "excesses_address:MsgAddress " +
    "= InternalMsgBody"
)]
public record DeployWallet : OpCodeTLBSchema<DeployWallet>, IDeserializableTLBSchema<DeployWallet>, IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// The address of the owner of the contract.
    /// </summary>
    public MsgAddress OwnerAddress { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address where TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessesAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public DeployWallet() { }

    /// <inheritdoc/>
    public DeployWallet(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        OwnerAddress = slice.Load<MsgAddress>();
        ExcessesAddress = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(OwnerAddress);
        builder.StoreSchema(ExcessesAddress);
    }
    public static DeployWallet Deserialize(ref CellSlice slice) => new(ref slice);
}
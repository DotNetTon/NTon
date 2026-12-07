using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.PTon.TLB;

[TLBSchema(0x6540CF85, "internal_deploy#6540cf85 " +
    "query_id:uint64 " +
    "excesses_address:MsgAddress " +
    "= InternalMsgBody"
)]
public record InternalDeploy :
    OpCodeTLBSchema<InternalDeploy>,
    IDeserializableTLBSchema<InternalDeploy>,
    IQuerySchema
{
    public ulong QueryId { get; init; }

    /// <summary>
    /// Address where TON <see cref="Excesses"/> will be sent.
    /// </summary>
    public MsgAddress ExcessesAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public InternalDeploy() { }

    /// <inheritdoc/>
    public InternalDeploy(ref CellSlice slice) : base(ref slice)
    {
        QueryId = slice.LoadUInt64();
        ExcessesAddress = slice.Load<MsgAddress>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(ExcessesAddress);
    }
    public static InternalDeploy Deserialize(ref CellSlice slice) => new(ref slice);
}
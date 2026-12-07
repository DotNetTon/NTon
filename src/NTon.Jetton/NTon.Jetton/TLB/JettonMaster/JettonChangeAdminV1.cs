using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Jetton.TLB;

/// <summary>
/// A request to change Jetton master smart contract <see cref="JettonMasterData.AdminAddress">admin</see>.
/// </summary>
[TLBSchema("change_admin#3 query_id:uint64 new_admin_address:MsgAddress = InternalMsgBody")]
public record JettonChangeAdminV1 : TLBSchema, IDeserializableTLBSchema<JettonChangeAdminV1>, IQuerySchema
{
    internal const uint OpCode = 0x00000003;
    public ulong QueryId { get; init; }

    /// <summary>
    /// The new owner address of the Jetton master smart contract.
    /// </summary>
    public MsgAddress NewAdminAddress { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public JettonChangeAdminV1() { }

    /// <inheritdoc/>
    public JettonChangeAdminV1(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt32(), ref slice);

        QueryId = slice.LoadUInt64();
        NewAdminAddress = slice.Load<MsgAddress>();
    }
    public override int GetPayloadSize() => 96 + NewAdminAddress.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(OpCode);
        builder.StoreUInt64(QueryId);
        builder.StoreSchema(NewAdminAddress);
    }
    public static JettonChangeAdminV1 Deserialize(ref CellSlice slice) => new(ref slice);
}